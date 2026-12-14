using AlternativePlay.Installers;
using HarmonyLib;
using IPA;
using SiraUtil.Zenject;
using System.Reflection;

namespace AlternativePlay
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class AlternativePlay
    {
        public const string assemblyName = "AlternativePlay";

        public static IPA.Logging.Logger Logger { get; private set; }

        [Init]
        public AlternativePlay(IPA.Logging.Logger logger, Zenjector zenjector)
        {
            AlternativePlay.Logger = logger;

            // Touching ProjectContext.Instance here creates the project context before SiraUtil has hooked it,
            // which leaves out SiraUtil's own bindings and hangs the game on startup. Let SiraUtil install us instead.
            zenjector.Install<AlternativePlayInstaller>(Location.App);
        }

        [OnStart]
        public void Start()
        {
            var harmonyInstance = new Harmony("com.kylon99.beatsaber.alternativeplay");
            harmonyInstance.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
