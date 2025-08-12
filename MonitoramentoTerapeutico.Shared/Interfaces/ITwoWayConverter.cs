namespace MonitoramentoTerapeutico.Shared.Interfaces
{
    public interface ITwoWayConverter<TType, TOtherType>
    {
        TOtherType Convert(TType source);

        TType Convert(TOtherType source);
    }
}
