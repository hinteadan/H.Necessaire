using System;
using System.Threading;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.UI.POCO
{
    public class HUIAuthInfo : IEquatable<HUIAuthInfo>
    {
        public static HUIAuthInfo NotAuthenticated() => new HUIAuthInfo();
        static readonly AsyncEventRaiser<HUIAuthInfoChangedEventArgs> authInfoChangedRaiser = new AsyncEventRaiser<HUIAuthInfoChangedEventArgs>(null);
        public static event AsyncEventHandler<HUIAuthInfoChangedEventArgs> OnAuthInfoChanged { add => authInfoChangedRaiser.OnEvent += value; remove => authInfoChangedRaiser.OnEvent -= value; }
        static readonly SemaphoreSlim raiseOnAuthInfoChangedSemaphore = new SemaphoreSlim(1, 1);
        static readonly TimeSpan raiseOnAuthInfoChangedSemaphoreTimeout = TimeSpan.FromSeconds(90);
        static HUIAuthInfo latestRaisedAuthInfo = null;
        internal static async Task RaiseOnAuthInfoChangedIfNecessary(HUIAuthInfo authInfo)
        {
            if (!(await HSafe.Run(async () => await raiseOnAuthInfoChangedSemaphore.WaitAsync(raiseOnAuthInfoChangedSemaphoreTimeout))).RefPayload(out var hasEntered) || !hasEntered)
                return;

            using (new ScopedRunner(null, _ => raiseOnAuthInfoChangedSemaphore.Release()))
            {
                if (authInfo == latestRaisedAuthInfo)
                    return;

                await authInfoChangedRaiser.Raise(authInfo);

                latestRaisedAuthInfo = authInfo;
            }
        }



        public bool IsAuthenticated { get; set; } = false;
        public HUIUserInfo UserInfo { get; set; }

        public static implicit operator HUIAuthInfo(SecurityContext securityContext)
            => securityContext.MorphIfNotNull(x => new HUIAuthInfo
            {
                IsAuthenticated = (x.Auth?.AccessToken).IsNotEmpty(),
                UserInfo = securityContext,
            }, defaultTo: NotAuthenticated());

        public bool Equals(HUIAuthInfo other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (GetType() != other.GetType()) return false;

            return IsAuthenticated == other.IsAuthenticated
                && UserInfo == other.UserInfo;
        }

        public override bool Equals(object obj) => Equals(obj as HUIAuthInfo);

        public override int GetHashCode()
            => (IsAuthenticated, UserInfo).GetHashCode();

        public static bool operator ==(HUIAuthInfo left, HUIAuthInfo right)
            => left is null ? right is null : left.Equals(right);

        public static bool operator !=(HUIAuthInfo left, HUIAuthInfo right)
            => !(left == right);
    }

    public class HUIAuthInfoChangedEventArgs : EventArgs
    {
        public HUIAuthInfoChangedEventArgs(HUIAuthInfo currentAuthInfo)
        {
            CurrentAuthInfo = currentAuthInfo ?? HUIAuthInfo.NotAuthenticated();
        }

        public HUIAuthInfo CurrentAuthInfo { get; }

        public static implicit operator HUIAuthInfoChangedEventArgs(HUIAuthInfo currentAuthInfo)
            => new HUIAuthInfoChangedEventArgs(currentAuthInfo);
    }
}
