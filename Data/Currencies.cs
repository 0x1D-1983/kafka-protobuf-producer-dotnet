using ProtoBuf;

namespace KafkaProtobufProducer.Data;

public static class Currencies
{
    public static readonly Currency EUR = new Currency {Code = "EUR", Name = "Euro", Symbol="€"};
    public static readonly Currency USD = new Currency {Code = "USD", Name = "US Dollar", Symbol="$"};
    public static readonly Currency GBP = new Currency {Code = "GBP", Name = "British Pound", Symbol="£"};
    
    // public static readonly Currency Dkk = new(DKK, "Danish krone", "kr.");
    // public static readonly Currency Pln = new(PLN, "Polish zloty", "zł");
    // public static readonly Currency Jpy = new(JPY, "Japanis yen", "¥", 0);


    public static readonly Currency Empty = new Currency();
}

// public partial class Currency
// {
//     public static Currency From(string currencyCode)
//         => currencyCode switch
//         {
//             Currencies.EUR => Currencies.Eur,
//             Currencies.USD => Currencies.Usd,
//             // Currencies.GBP => Currencies.Gbp,
//             // Currencies.DKK => Currencies.Dkk,
//             // Currencies.PLN => Currencies.Pln,
//             // Currencies.JPY => Currencies.Jpy,
//             _ => throw new ArgumentOutOfRangeException($"Unsupported currency '{currencyCode}"),
//         };
//     public static bool TryFrom(string currencyCode, out Currency ccy)
//     {
//         switch (currencyCode)
//         {
//             case Currencies.EUR:
//                 {
//                     ccy = Currencies.Eur;
//                     return true;
//                 }
//             case Currencies.USD:
//                 {
//                     ccy = Currencies.Usd;
//                     return true;
//                 }
//             case Currencies.GBP:
//                 {
//                     ccy = Currencies.Gbp;
//                     return true;
//                 }
//             // case Currencies.DKK:
//             //     {
//             //         ccy = Currencies.Dkk;
//             //         return true;
//             //     }
//             // case Currencies.PLN:
//             //     {
//             //         ccy = Currencies.Pln;
//             //         return true;
//             //     }
//             // case Currencies.JPY:
//             //     {
//             //         ccy = Currencies.Jpy;
//             //         return true;
//             //     }
//             default:
//                 {
//                     ccy = new Currency();
//                     return false;
//                 }
//         }
//     }

// }
