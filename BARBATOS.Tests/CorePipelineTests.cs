using System.Threading.Tasks;
using Xunit;
using BARBATOS.Core.Events;
using BARBATOS.Core.Pipeline;
using BARBATOS.Core.Security;

namespace BARBATOS.Tests
{
    public class CorePipelineTests
    {
        [Fact]
        public void TestRouter_IdentifiesWorkshopPrint()
        {
            var router = new Router();
            var intention = router.Route("lance l'impression sur Ender 3");

            Assert.Equal("Workshop.Print", intention.IntentName);
            Assert.True(intention.Score > 0.8);
            Assert.Equal("Ender3", intention.Parameters["printer"]);
        }

        [Fact]
        public void TestPlanner_BuildsCorrectStepCount()
        {
            var router = new Router();
            var planner = new Planner();

            var intention = router.Route("lance l'impression");
            var plan = planner.BuildPlan(intention);

            Assert.True(plan.IsValid);
            Assert.Equal(2, plan.Steps.Count);
        }

        [Fact]
        public async Task TestDispatcher_BlocksCriticalActionsInSafeMode()
        {
            var security = SecurityManager.Instance;
            security.IsSafeMode = true; // Activer le Safe Mode

            var dispatcher = new Dispatcher(security);
            var router = new Router();
            var planner = new Planner();

            var intention = router.Route("lance l'impression");
            var plan = planner.BuildPlan(intention);

            // Doit être bloqué / retourner false car l'impression contient une étape critique
            bool result = await dispatcher.ExecutePlanAsync(plan);
            Assert.False(result);
        }

        [Fact]
        public async Task TestEventBus_PublishesCorrectly()
        {
            string receivedPayload = "";
            EventBus.Instance.Subscribe("TestEvent", data =>
            {
                receivedPayload = data.ToString() ?? "";
                return Task.CompletedTask;
            });

            await EventBus.Instance.PublishAsync("TestEvent", "Hello Barbatos");
            Assert.Equal("Hello Barbatos", receivedPayload);
        }
    }
}
