using Cysharp.Threading.Tasks;
using UnityEngine;

namespace VitalRouter.Runtime
{
    public static class Initializer
    {
#if UNITY_EDITOR
        // Without a domain reload (Enter Play Mode Options, or Unity 7+ where it no longer exists),
        // static state survives between play sessions. Drop what the previous session left on Router.Default.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetDefaultRouter()
        {
            Router.Default.Reset();
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Registers()
        {
            Router.RegisterAsyncLock(() => new UniTaskAsyncLock());
            Router.RegisterYieldAction(async cancellationToken =>
            {
#if VITALROUTER_UNITASK_INTEGRATION
                await UniTask.Yield(cancellationToken);
#elif UNITY_2023_2_OR_NEWER
                await Awaitable.NextFrameAsync(cancellationToken);
#endif
            });
        }
    }
}
