namespace KafkaProtobufProducer.Data;

public static class Currencies
{
    public static readonly Currency EUR = new Currency {Code = "EUR", Name = "Euro", Symbol="€"};
    public static readonly Currency USD = new Currency {Code = "USD", Name = "US Dollar", Symbol="$"};
    public static readonly Currency GBP = new Currency {Code = "GBP", Name = "British Pound", Symbol="£"};

    public static readonly Currency Empty = new Currency();
}