using IPA;
using SiraUtil.Zenject;
using IPALogger = IPA.Logging.Logger;

namespace ExpCounter
{
    [Plugin(RuntimeOptions.DynamicInit), NoEnableDisable]
    public class Plugin
    {
        internal static Plugin Instance { get; private set; }

        [Init]
        public Plugin(IPALogger logger, Zenjector zenject)
        {
            zenject.UseLogger(logger);
            zenject.UseMetadataBinder<Plugin>();
        }
    }
}
