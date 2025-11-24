using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
//using static Android.Icu.Text.IDNA;
//using static Android.Provider.ContactsContract.CommonDataKinds;

namespace Learn1.Pages
{
    internal class Ders1 : ContentPage
    {
        
        
        Entry usernameEntry;
        Entry passwordEntry;
    //    string connectionString =
    //"@server=(localdb)\mssqllocaldb;initial catalog = ETrade; integrated security = true";
        public Ders1()
        {
            this.BackgroundColor("#1A001F".ToColor());
            
            usernameEntry = new Entry
            {
                Placeholder = "Kullanıcı Adı"
                
            };
            passwordEntry = new Entry
            {
                Placeholder = "Şifre",
                IsPassword = true
            };
            var loginbutton = new Button
            {
                Text = "Giriş yap "
            };
            loginbutton.Clicked += OnLoginClicked;
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 15,
                
                Children =
                {
                    new Image
                    {
                        Source = "logo1.png",
                        HeightRequest = 150,
                        HorizontalOptions = LayoutOptions.Center
                    },
                    new Label
                    {
                        Text = "Giriş Yap",
                        FontSize = 24,
                        HorizontalOptions = LayoutOptions.Center
                    },
                    usernameEntry.SizeRequest(250,30),
                    passwordEntry.SizeRequest(250,30),
                    loginbutton.SizeRequest(250,30)
                }
            };
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string user = usernameEntry.Text;
            string pass = passwordEntry.Text;
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                await DisplayAlert("Hata!", "Kullanıcı adı veya şifre boş", "Tamam");
                return;
            }
            if((await GetData(user, pass)) == -1)
            {
                await DisplayAlert("Hata!", "Kullanıcı adı veya şifre yanlış", "Tamam");
                return;
            }
            if(await GetData(user,pass) != -1)
            await DisplayAlert("Başarılı", "Giriş yapıldı", "Tamam");
            UserSession.username = user;
            UserSession.id = await GetData(user, pass);
            await Navigation.PushAsync(new HomePage());
        }

        [Obsolete]
        private async Task<int> GetData(string _username, string _password)
        {

            string connStr = "Server = tcp:okanakarsu.database.windows.net,1433; Initial Catalog = Notz; Persist Security Info = False; User ID = CloudSA085dd88a; Password =Okanakarsu1074; MultipleActiveResultSets = False; Encrypt = True; TrustServerCertificate = False; Connection Timeout = 30;";
            using (var conn = new SqlConnection(connStr))
            {
                await conn.OpenAsync();

                //string query = "select count(*) FROM notz WHERE _username = @u AND _password = @p";
                string query = "SELECT UserID FROM Users WHERE Username=@u AND Password=@p";


                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", _username);
                    cmd.Parameters.AddWithValue("@p", _password);

                    var result = await cmd.ExecuteScalarAsync();

                    if (result == null)
                        return -1;

                    return Convert.ToInt32(result);
                }

            }
        }
    }

}