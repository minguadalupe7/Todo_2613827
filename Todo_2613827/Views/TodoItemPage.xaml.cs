using Todo_2613827.Data;
using Todo_2613827.Models;

namespace Todo_2613827.Views;

    [QueryProperty("Item", "Item")]
    public partial class TodoItemPage : ContentPage
    {
        TodoItem item;

        public TodoItem Item
        {
            get => BindingContext as TodoItem;
            set => BindingContext = value;
        }

        TodoItemDatabase database;

        public TodoItemPage(TodoItemDatabase todoItemDatabase)
        {
            InitializeComponent();
            database = todoItemDatabase;
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Item.Name))
            {
                await DisplayAlert("Name Required", "Please enter a name for the todo item.", "OKI");
                return;
            }
            await database.SaveItemAsync(Item);

            await Shell.Current.GoToAsync("..");
        }

        private async void Button_Clicked_1(object sender, EventArgs e)
        {
            if (Item.ID == 0)
                return;

            await database.DeleteItemAsync(Item);
            await Shell.Current.GoToAsync("..");
        }

        private async void Button_Clicked_2(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
