using ImmichFrame.Core.Api;
using ImmichFrame.Core.Exceptions;
using ImmichFrame.Core.Interfaces;
using ImmichFrame.Core.Logic.AccountSelection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace ImmichFrame.Core.Tests.Logic.AccountSelection
{
    [TestFixture]
    public class BloomFilterAssetAccountTrackerTests
    {
        private static IAccountImmichFrameLogic CreateAccount(long totalAssets)
        {
            var mock = new Mock<IAccountImmichFrameLogic>();
            mock.Setup(a => a.GetTotalAssets()).ReturnsAsync(totalAssets);
            return mock.Object;
        }

        [Test]
        public async Task ForAsset_RecordedAsset_ResolvesToItsAccount()
        {
            var account = CreateAccount(10);
            var assetId = Guid.NewGuid();
            var tracker = new BloomFilterAssetAccountTracker(NullLogger<BloomFilterAssetAccountTracker>.Instance);
            await tracker.RecordAssetLocation(account, assetId);

            var result = await tracker.ForAsset(assetId, a => Task.FromResult(a));

            Assert.That(result, Is.SameAs(account));
        }

        [Test]
        public async Task ForAsset_UnrecordedAsset_ThrowsAssetNotFound()
        {
            // The tracker only knows what was recorded; the strategy falls back to the
            // accounts directly when this throws.
            var account = CreateAccount(10);
            var tracker = new BloomFilterAssetAccountTracker(NullLogger<BloomFilterAssetAccountTracker>.Instance);
            await tracker.RecordAssetLocation(account, Guid.NewGuid());

            var ex = Assert.ThrowsAsync<AssetNotFoundException>(
                () => tracker.ForAsset(Guid.NewGuid(), a => Task.FromResult(a)));
            Assert.That(ex!.Message, Does.Contain("filter"));
        }
    }
}