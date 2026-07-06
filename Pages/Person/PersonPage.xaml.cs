using MyMauiApp.Models;
using System.Collections.Generic;

namespace MyMauiApp.Pages;

public partial class PersonPage : BasePage
{
    public PersonPage()
    {
        InitializeComponent();
    }

    public async void OnNewButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = string.Empty;

        await App.PersonRepo.AddNewPerson(newPerson.Text);
        statusMessage.Text = App.PersonRepo.StatusMessage;
        newPerson.Text = string.Empty;
    }

    public async void OnGetButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = string.Empty;

        List<Person> people = await App.PersonRepo.GetAllPeople();
        peopleList.ItemsSource = people;
    }
}