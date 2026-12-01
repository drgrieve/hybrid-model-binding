using Xunit;

namespace HybridModelBinding.Tests
{
    /// <summary>
    /// A form that fails validation is re-rendered from ModelState, so the binder has to record what was posted there,
    /// as MVC's own binders do. Otherwise the user's input is lost.
    /// </summary>
    [Collection(nameof(TestApp))]
    public class ModelStateTests
    {
        private readonly TestApp app;

        public ModelStateTests(TestApp app)
        {
            this.app = app;
        }

        [Fact]
        public async Task Posted_form_values_are_recorded_in_model_state()
        {
            var values = await app.PostFormAsync<Dictionary<string, string>>(
                "/test/attempted-values",
                ("Name", "not-an-email"),
                ("Id", "9"),
                ("Address.City", "Cairns"));

            // Nested objects already go through MVC's binders, which record their values.
            Assert.Equal("Cairns", values.GetValueOrDefault("Address.City"));

            Assert.Equal("not-an-email", values.GetValueOrDefault("Name"));
            Assert.Equal("9", values.GetValueOrDefault("Id"));
        }
    }
}
