using Microsoft.Maui.Controls;
using System.Data.SqlClient;

namespace Learn1.Pages
{
    public class EditNotePage : ContentPage
    {
        int _noteId;
        Editor _editor;

        public EditNotePage(int noteId)
        {
            _noteId = noteId;

            BackgroundColor = Color.FromArgb("#0B000D");

            _editor = new Editor
            {
                BackgroundColor = Color.FromArgb("#120016"),
                TextColor = Colors.White,
                FontSize = 16,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.FillAndExpand
            };

            var saveBtn = new Button
            {
                Text = "Save",
                BackgroundColor = Colors.Purple,
                TextColor = Colors.White,
                CornerRadius = 8,
                HeightRequest = 45
            };
            saveBtn.Clicked += SaveBtn_Clicked;

            Content = new VerticalStackLayout
            {
                Padding = new Thickness(20),
                Children = { _editor, saveBtn }
            };
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            _editor.Text = await LoadNoteText(_noteId);
        }

        private async Task<string> LoadNoteText(int noteId)
        {
            string connStr = "Server=tcp:okanakarsu.database.windows.net,1433;Initial Catalog=notz;Persist Security Info=False;User ID=CloudSA085dd88a;Password=Okanakarsu1074;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            using (var conn = new SqlConnection(connStr))
            {
                await conn.OpenAsync();

                string query = "SELECT NoteText FROM Notes WHERE NoteID = @id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", noteId);

                    var result = await cmd.ExecuteScalarAsync();
                    return result?.ToString() ?? "";
                }
            }
        }

        private async void SaveBtn_Clicked(object sender, EventArgs e)
        {
            string connStr = "Server=tcp:okanakarsu.database.windows.net,1433;Initial Catalog=notz;Persist Security Info=False;User ID=CloudSA085dd88a;Password=Okanakarsu1074;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            using (var conn = new SqlConnection(connStr))
            {
                await conn.OpenAsync();

                string query = "UPDATE Notes SET NoteText = @text WHERE NoteID = @id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@text", _editor.Text);
                    cmd.Parameters.AddWithValue("@id", _noteId);

                    await cmd.ExecuteNonQueryAsync();
                }
            }

            await DisplayAlert("Bilgi", "Not güncellendi!", "Tamam");
            await Navigation.PopAsync();
        }
    }
}
