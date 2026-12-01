using eAgenda.Testes.e2e.Compartilhado;
using Microsoft.Playwright;

namespace eAgenda.Testes.e2e.Modulos.Contatos;

[TestClass]
public sealed class ContatoE2ETests : E2ETestsBase
{
    [TestMethod]
    public async Task Deve_Cadastrar_Contato_Corretamente()
    {
        // Arranjo
        await CadastrarUsuarioAsync();

        await page.GotoAsync($"{baseUrl}/Contato/Cadastrar");

        // Ação

        await page.GetByLabel("Nome").FillAsync("Vasco Gama");
        await page.GetByLabel("E-mail").FillAsync("vasco@gmail.com");
        await page.GetByLabel("Telefone").FillAsync("(47) 99999-7777");
        await page.GetByLabel("Cargo").FillAsync("Jogador");
        await page.GetByLabel("Empresa").FillAsync("Copa Do Brasil");

        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        // Após redirecionamento do cadastro para listagem
        ILocator card = page.Locator(".card").Filter(new() { HasText = "Vasco Gama" });

        // Asserção

        await Assertions.Expect(card).ToBeVisibleAsync();
        await Assertions.Expect(card.Locator(".card-title")).ToHaveTextAsync("Vasco Gama");
        await Assertions.Expect(card.GetByText("vasco@gmail.com", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(card.GetByText("(47) 99999-7777", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(card.GetByText("Jogador", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(card.GetByText("Copa Do Brasil", new() { Exact = true })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task Deve_Editar_Contato_Corretamente()
    {
        // Arranjo
        await CadastrarUsuarioAsync();

        await page.GotoAsync($"{baseUrl}/Contato/Cadastrar");

        await page.GetByLabel("Nome").FillAsync("Vasco Gama");
        await page.GetByLabel("E-mail").FillAsync("vasco@gmail.com");
        await page.GetByLabel("Telefone").FillAsync("(47) 99999-7777");
        await page.GetByLabel("Cargo").FillAsync("Jogador");
        await page.GetByLabel("Empresa").FillAsync("Copa Do Brasil");

        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        // Após redirecionamento do cadastro para listagem
        ILocator card = page.Locator(".card").Filter(new()
        {
            Has = page.Locator(".card-title").GetByText("Vasco Gama", new() { Exact = true })
        });

        await card.GetByRole(AriaRole.Link, new() { Name = "Editar", Exact = true }).ClickAsync();

        // Ação

        await page.GetByLabel("Nome").FillAsync("Victor");
        await page.GetByLabel("E-mail").FillAsync("vasco2@gmail.com");
        await page.GetByLabel("Telefone").FillAsync("(47) 99999-7772");
        await page.GetByLabel("Cargo").FillAsync("Jogador2");
        await page.GetByLabel("Empresa").FillAsync("Copa Do Brasil2");

        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        ILocator cardEditado = page.Locator(".card").Filter(new() { HasText = "Victor" });

        // Asserção

        await Assertions.Expect(cardEditado).ToBeVisibleAsync();
        await Assertions.Expect(cardEditado.Locator(".card-title")).ToHaveTextAsync("Victor");
        await Assertions.Expect(cardEditado.GetByText("vasco2@gmail.com", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(cardEditado.GetByText("(47) 99999-7772", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(cardEditado.GetByText("Jogador2", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(cardEditado.GetByText("Copa Do Brasil2", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(card).ToHaveCountAsync(0);

    }

    [TestMethod]
    public async Task Deve_Excluir_Contato_Corretamente()
    {
        // Arranjo
        await CadastrarUsuarioAsync();

        await page.GotoAsync($"{baseUrl}/Contato/Cadastrar");

        await page.GetByLabel("Nome").FillAsync("Vasco Gama");
        await page.GetByLabel("E-mail").FillAsync("vasco@gmail.com");
        await page.GetByLabel("Telefone").FillAsync("(47) 99999-7777");
        await page.GetByLabel("Cargo").FillAsync("Jogador");
        await page.GetByLabel("Empresa").FillAsync("Copa Do Brasil");

        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        // Após redirecionamento do cadastro para listagem
        ILocator card = page.Locator(".card").Filter(new()
        {
            Has = page.Locator(".card-title").GetByText("Vasco Gama", new() { Exact = true })
        });

        await card.GetByRole(AriaRole.Link, new() { Name = "Excluir", Exact = true }).ClickAsync();

        // Ação
        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar", Exact = true }).ClickAsync();

        // Asserção

        await Assertions.Expect(card).ToHaveCountAsync(0);
        await Assertions.Expect(page.GetByRole(AriaRole.Alert))
            .ToHaveTextAsync("Nenhum contato cadastrado.");
    }

}
