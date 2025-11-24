using Learn1.Pages;

namespace Learn1
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            this
            .FlyoutBehavior(FlyoutBehavior.Disabled)
            .Items(
                new ShellContent()
                .Title("Home")
                .ContentTemplate(() => new Ders1())
            //.ContentTemplate(() => new HomePage())

            );
        }
    }
}
