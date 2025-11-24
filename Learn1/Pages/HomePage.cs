using System.Data.SqlClient;
using Learn1.Models;
using Microsoft.Maui.Controls;

namespace Learn1.Pages
{
    public class HomePage : ContentPage
    {
        string text;
        private CollectionView notesList;



        [Obsolete]
        public HomePage()
        {
            BackgroundColor = Color.FromArgb("#0B000D"); // Siyah-mor karýþýmý

            var sidebar = new VerticalStackLayout
            {
                BackgroundColor = Color.FromArgb("#120016"),
                WidthRequest = 220,
                Padding = new Thickness(20, 20),
            };

            var sidebarTitle = new Label
            {
                Text = "Notes:",
                FontSize = 22,
                TextColor = Colors.White,
                Margin = new Thickness(0, 0, 0, 20)
            };

            var logo = new Image
            {
                Source = "logo1.png",
                HeightRequest = 90,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            var underline = new BoxView
            {
                HeightRequest = 1,
                BackgroundColor = Colors.Gray,
                HorizontalOptions = LayoutOptions.Fill,
                Margin = new Thickness(0, 0, 0, 20)
            };
            sidebar.Add(logo);
            sidebar.Add(sidebarTitle);
            sidebar.Add(underline);

            var newNoteBtn = new Button
            {
                Text = "New Note",
                BackgroundColor = Color.FromArgb("#21002A"),
                TextColor = Colors.White,
                CornerRadius = 8,
                HeightRequest = 45
            };

            
            newNoteBtn.Clicked += async (s, e) =>
            {
                //await DisplayAlert("Bilgi", UserSession.id.ToString(), "Tamam");
                await Navigation.PushAsync(new Nots());
            };

            sidebar.Add(newNoteBtn);

         

            var contentArea = new VerticalStackLayout
            {
                BackgroundColor = Color.FromArgb("#0B000D"),
                Padding = new Thickness(30),
                Spacing = 15
            };
            var not = new Editor
            {
                Text = "Welcome to NOTZ! Start by creating a new note.",
                IsReadOnly = true,
                BackgroundColor = Color.FromArgb("#120016"),
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.FillAndExpand
            };
            var emptyText = new Label
            {
                Text = "No notes available",
                TextColor = Colors.Gray,
                FontSize = 18,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            notesList = new CollectionView
            {
                BackgroundColor = Color.FromArgb("#0B000D"),
                SelectionMode = SelectionMode.None,
                ItemTemplate = new DataTemplate(() =>
                {
                    var noteText = new Label
                    {
                        TextColor = Colors.White,
                        FontSize = 16,
                        LineBreakMode = LineBreakMode.WordWrap,
                        VerticalOptions = LayoutOptions.Center
                    };
                    noteText.SetBinding(Label.TextProperty, "Title");

                    var editBtn = new Button
                    {
                        Text = "Edit",
                        BackgroundColor = Colors.Purple,
                        TextColor = Colors.White,
                        CornerRadius = 6,
                        WidthRequest = 70
                    };
                    editBtn.SetBinding(Button.CommandParameterProperty, "NoteID");

                    editBtn.Clicked += async (s, e) =>
                    {
                        int id = (int)((Button)s).CommandParameter;
                        await Navigation.PushAsync(new EditNotePage(id));
                    };

                    var deleteBtn = new Button
                    {
                        Text = "Delete",
                        BackgroundColor = Colors.DarkRed,
                        TextColor = Colors.White,
                        CornerRadius = 6,
                        WidthRequest = 70
                    };
                    deleteBtn.SetBinding(Button.CommandParameterProperty, "NoteID");

                    deleteBtn.Clicked += async (s, e) =>
                    {
                        int id = (int)((Button)s).CommandParameter;

                        await DeleteNote(id);

                        notesList.ItemsSource = await GetAllNotes(UserSession.id);

                        await DisplayAlert("Bilgi", "Not silindi!", "Tamam");
                    };

                    //    return new Frame
                    //    {
                    //        BackgroundColor = Color.FromArgb("#120016"),
                    //        CornerRadius = 10,
                    //        Padding = 12,
                    //        Margin = new Thickness(0, 10),
                    ////        Content = new HorizontalStackLayout
                    ////        {
                    ////            Children =
                    ////{
                    ////    noteText,
                    ////    editBtn,
                    ////    deleteBtn
                    ////}
                    ////        }


                    //    };
                    return new Frame
                    {
                        BackgroundColor = Color.FromArgb("#120016"),
                        CornerRadius = 10,
                        Padding = 12,
                        Margin = new Thickness(0, 10),
                        Content = CreateNoteRow(noteText, editBtn, deleteBtn)
                    };


                })
            };





            contentArea.Add(not);
            contentArea.Add(notesList);




            var grid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = 0 }, 
                    new RowDefinition { Height = GridLength.Star } 
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = 220 }, 
                    new ColumnDefinition { Width = GridLength.Star } 
                }
            };

     

            grid.Add(sidebar, 0, 1);
            grid.Add(contentArea, 1, 1);
            
            //not.Text = GetData(UserSession.id);
            Content = grid;
        }
        void addNote() {
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var allNotes = await GetAllNotes(UserSession.id);

            notesList.ItemsSource = allNotes;
        }

        private async Task DeleteNote(int noteId)
        {
            string connStr = "Server=tcp:okanakarsu.database.windows.net,1433;Initial Catalog=notz;Persist Security Info=False;User ID=CloudSA085dd88a;Password=Okanakarsu1074;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            using (var conn = new SqlConnection(connStr))
            {
                await conn.OpenAsync();

                string query = "DELETE FROM Notes WHERE NoteID = @id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", noteId);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        private async Task<List<NoteModel>> GetAllNotes(int userId)
        {
            var notes = new List<NoteModel>();

            string connStr = "Server=tcp:okanakarsu.database.windows.net,1433;Initial Catalog=notz;Persist Security Info=False;User ID=CloudSA085dd88a;Password=Okanakarsu1074;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            using (var conn = new SqlConnection(connStr))
            {
                await conn.OpenAsync();

                string query = @"
            SELECT NoteID, Title 
            FROM Notes 
            WHERE UserID = @id
            ORDER BY CreatedDate DESC;
        ";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            notes.Add(new NoteModel
                            {
                                NoteID = reader.GetInt32(0),
                                Title = reader.GetString(1)
                            });
                        }
                    }
                }
            }

            return notes;
        }
        private Grid CreateNoteRow(Label noteText, Button editBtn, Button deleteBtn)
        {
            var grid = new Grid
            {
                ColumnDefinitions =
        {
            new ColumnDefinition { Width = GridLength.Star },
            new ColumnDefinition { Width = GridLength.Auto }
        },
                VerticalOptions = LayoutOptions.Center
            };

            
            grid.Add(noteText, 0, 0);

            
            var buttonStack = new HorizontalStackLayout
            {
                Spacing = 10,
                VerticalOptions = LayoutOptions.Center,
                Children = { editBtn, deleteBtn }
            };

            grid.Add(buttonStack, 1, 0);

            return grid;
        }







    }

}