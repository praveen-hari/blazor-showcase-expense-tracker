using Microsoft.AspNetCore.Components.Server.Circuits;
using System.Globalization;

namespace ExpenseTracker.Service
{
    public class CultureCircuitHandler : CircuitHandler
    {
        public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            var culture = new CultureInfo("en-US");
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            
            return base.OnConnectionUpAsync(circuit, cancellationToken);
        }
    }
}
