using Learn1.Pages;

namespace Learn1
{
    public partial class App : Application
    {
        public App()
        {
            this.Resources(AppStyles.Default).MainPage(new NavigationPage(new Ders1()));
            
        }

       
    }
}
