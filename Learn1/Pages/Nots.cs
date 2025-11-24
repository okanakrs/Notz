using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
//using static Android.Provider.Contacts.Intents;

namespace Learn1.Pages;

public class Nots : ContentPage
{
	public Nots()
	{
        this.BackgroundColor = Color.FromArgb("#0B000D");


        var noteEditor = new Editor
        {
            Placeholder = "Notunu yaz kanka...",
            AutoSize = EditorAutoSizeOption.TextChanges,
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#120016"),
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill,
            Margin = new Thickness(20)
        };
        var title = new Entry 
        { 
            Placeholder ="Baþlýðý giriniz.",
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#120016"),
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            
        };
        var saveButton = new Button { BackgroundColor = Color.FromArgb("#21002A"), TextColor = Colors.White, Text = "Kaydet", HeightRequest = 45, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(20,0) };
        saveButton.Clicked += async (s, e) =>
        {
            string connStr = "Server = tcp:okanakarsu.database.windows.net,1433; Initial Catalog = Notz; Persist Security Info = False; User ID = CloudSA085dd88a; Password =Okanakarsu1074; MultipleActiveResultSets = False; Encrypt = True; TrustServerCertificate = False; Connection Timeout = 30;";

            string note = noteEditor.Text;
            using (var conn = new SqlConnection(connStr))
            {
                await conn.OpenAsync();

                //string query = "select count(*) FROM notz WHERE _username = @u AND _password = @p";
                //string query2 = "select * FROM notz WHERE _username = @u AND _password = @p";
                string query = "INSERT INTO notes(userId, noteText, createdDate, title) VALUES(@uid, @text, GETDATE(),@title)";

               
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", UserSession.id);
                    cmd.Parameters.AddWithValue("@text", noteEditor.Text);
                    cmd.Parameters.AddWithValue("@title", title.Text);
                    if(noteEditor.Text is null)
                        {
                        await DisplayAlert("Hata", "Not boþ olamaz!", "Tamam");
                        return;
                    }
                    await cmd.ExecuteNonQueryAsync();
                }

            }
            await DisplayAlert("Bilgi", "Notunuz kaydedildi!", "Tamam");
            await Navigation.PopAsync();
        };
        Content = new VerticalStackLayout
		{
			Children = {
				
                title.WidthRequest(350),
                noteEditor,
                saveButton

            }
		};
	}
}