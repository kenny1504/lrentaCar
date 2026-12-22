using System.Globalization;
using System.Resources;
using System.Text;
using LRentACar.Core;

namespace LRentACar.Infrastructure;

internal sealed record ReservationEmailRow(string Label, string Value, bool Highlight = false);

internal sealed record ReservationEmailContent(
    string Subject, string Body, string Number, string ReviewUrl,
    IReadOnlyList<ReservationEmailRow> Details, IReadOnlyList<ReservationEmailRow> Pricing,
    IReadOnlyList<string> Notices);

internal static class ReservationEmailMessage
{
    private static readonly ResourceManager Resources = new(
        "LRentACar.Infrastructure.Resources.ReservationEmailMessages", typeof(ReservationEmailMessage).Assembly);

    public static ReservationEmailContent Create(Reservation reservation, BusinessSettings business, Uri publicBaseUri)
    {
        var number = ReservationSnapshots.Number(reservation.Id);
        var quote = ReservationSnapshots.Quote(reservation);
        var pendingLocationCharge = ReservationLocationCharges.RequiresAssessment(quote);
        var details = CreateDetails(reservation, quote);
        var pricing = CreatePricing(quote, pendingLocationCharge);
        var notices = CreateNotices(quote, pendingLocationCharge);
        var reviewUrl = new Uri(publicBaseUri, $"/admin/reservas/{reservation.Id.ToString(CultureInfo.InvariantCulture)}").AbsoluteUri;
        var body = new StringBuilder()
            .AppendLine(Get("Business", business.Name))
            .AppendLine(Get("Introduction"))
            .AppendLine()
            .AppendLine($"{Get("ReferenceLabel")}: {number}");
        foreach (var row in details)
            body.AppendLine($"{row.Label}: {row.Value}");
        body.AppendLine();
        foreach (var row in pricing)
            body.AppendLine($"{row.Label}: {row.Value}");
        body.AppendLine();
        foreach (var notice in notices)
            body.AppendLine(notice);
        body.AppendLine(Get("ReviewLink", reviewUrl));
        return new ReservationEmailContent(Get("Subject", number), body.ToString(), number, reviewUrl, details, pricing, notices);
    }

    private static IReadOnlyList<ReservationEmailRow> CreateDetails(Reservation reservation, ReservationQuote quote)
    {
        var details = new List<ReservationEmailRow> { new(Get("VehicleLabel"), quote.VehicleName) };
        var customerName = ReservationSnapshots.CustomerName(reservation.CustomerFirstName, reservation.CustomerLastName);
        if (customerName.Length > 0)
            details.Add(new(Get("CustomerLabel"), customerName));
        details.Add(new(Get("CustomerWhatsAppLabel"), reservation.CustomerMobilePhone));
        if (!string.IsNullOrWhiteSpace(reservation.CustomerEmail))
            details.Add(new(Get("CustomerEmailLabel"), reservation.CustomerEmail));

        details.Add(new(Get("PickupLabel"), Get("DateAndPlace", quote.PickupAt.ToString("d", CultureInfo.CurrentCulture),
            ReservationMessageText.PlaceName(quote.PickupLocationName))));
        if (!string.IsNullOrWhiteSpace(quote.PickupLocationAddress))
            details.Add(new(Get("PickupAddressLabel"), quote.PickupLocationAddress));
        details.Add(new(Get("ReturnLabel"), Get("DateAndPlace", quote.ReturnAt.ToString("d", CultureInfo.CurrentCulture),
            ReservationMessageText.PlaceName(quote.ReturnLocationName))));
        if (!string.IsNullOrWhiteSpace(quote.ReturnLocationAddress))
            details.Add(new(Get("ReturnAddressLabel"), quote.ReturnLocationAddress));

        var unitKey = quote.Period == "hour"
            ? quote.RentalUnits == 1 ? "Hour" : "Hours"
            : quote.RentalUnits == 1 ? "Day" : "Days";
        details.Add(new(Get("DurationLabel"), $"{quote.RentalUnits.ToString(CultureInfo.CurrentCulture)} {ReservationMessageText.Get(unitKey)}"));
        return details.ToArray();
    }

    private static IReadOnlyList<ReservationEmailRow> CreatePricing(ReservationQuote quote, bool pendingLocationCharge)
    {
        var pricing = new List<ReservationEmailRow> { new(Get("RentalSubtotalLabel"), Money(quote.Currency, quote.Total)) };
        if (quote.DepositUsd is { } deposit)
            pricing.Add(new(Get("DepositLabel"), Money("USD", deposit)));

        var payment = quote.PaymentTotals;
        var totalLabel = Get(pendingLocationCharge ? "PaymentTotalBeforeLocationChargeLabel" : "PaymentTotalLabel");
        if (payment.TotalUsd is { } totalUsd)
            pricing.Add(new(totalLabel, Money("USD", totalUsd), Highlight: true));
        else if (payment.UsesSeparateCurrencies && payment.DepositUsd is { } depositUsd)
            pricing.Add(new(totalLabel, Get("SeparateCurrencyTotal", Money(payment.RentalCurrency, payment.RentalSubtotal), Money("USD", depositUsd)), Highlight: true));
        else if (!payment.HasKnownDeposit)
            pricing.Add(new(Get("PaymentTotalPendingLabel"), Get("DepositNotRecorded"), Highlight: true));
        return pricing.ToArray();
    }

    private static IReadOnlyList<string> CreateNotices(ReservationQuote quote, bool pendingLocationCharge)
    {
        var notices = new List<string>();
        if (quote.InsuranceIncluded == true)
            notices.Add(ReservationMessageText.Get("InsuranceIncluded"));
        if (pendingLocationCharge)
            notices.Add(ReservationMessageText.Get("LocationChargeNotice"));
        notices.Add(Get("ConfirmationPending"));
        return notices.ToArray();
    }

    private static string Money(string currency, decimal amount) => $"{currency} {amount.ToString("N2", CultureInfo.CurrentCulture)}";

    internal static string Get(string key, params object[] arguments)
    {
        var text = Resources.GetString(key, CultureInfo.CurrentUICulture)
            ?? throw new MissingManifestResourceException($"Missing reservation email resource: {key}");
        return arguments.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, arguments);
    }
}
