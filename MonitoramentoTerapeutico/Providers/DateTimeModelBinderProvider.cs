using Microsoft.AspNetCore.Mvc.ModelBinding;
using MonitoramentoTerapeutico.Binders;
using System;

namespace MonitoramentoTerapeutico.Providers
{
    public class DateTimeModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            var modelType = context.Metadata.ModelType;

            // Aplicar o binder customizado para DateTime e DateTime?
            if (modelType == typeof(DateTime) || modelType == typeof(DateTime?))
            {
                return new DateTimeModelBinder();
            }

            return null;
        }
    }
}
