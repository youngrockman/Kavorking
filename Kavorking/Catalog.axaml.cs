using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Kavorking.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Kavorking;

public partial class Catalog : Window
{
    private User _user;

    public Catalog()
    {
        InitializeComponent();
        LogoBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "Images/logo.png");
        RoomsBox.SelectionChanged -= RoomsBox_SelectionChanged;
        Add_But.IsVisible = false;
        Book_But.IsVisible = false;
        SearchBox.IsVisible = false;
        CapBox.IsVisible = false;
        HourCostBox.IsVisible = false;
        TypeBox.IsVisible = false;
        InstrBox.IsVisible = false;
        PriceRangeBox.IsVisible = false;
        Get();
    }

    public Catalog(Models.User user)
    {
        InitializeComponent();
        _user = user;
        using var context = new DemoContext();
        LogoBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "Images/logo.png");
        var role = context.Roles.FirstOrDefault(x=>x.Id == _user.RoleId).Name;
        RoleBox.Text = role;
        FullNameBox.Text = _user.FullName;
        CheckRoles();
        Get();
        LoadTypeBox();
        LoadInstrBox();

    }

    private void CheckRoles()
    {
        try
        {
            if (_user.RoleId == 1)
            {
                RoomsBox.SelectionChanged -= RoomsBox_SelectionChanged;
                Add_But.IsVisible = false;
                Book_But.IsVisible = false;
                SearchBox.IsVisible = false;
                CapBox.IsVisible = false;
                HourCostBox.IsVisible = false;
                TypeBox.IsVisible = false;
                InstrBox.IsVisible = false;
                PriceRangeBox.IsVisible = false;
            }

            if (_user.RoleId == 2)
            {
                RoomsBox.SelectionChanged -= RoomsBox_SelectionChanged;
                Add_But.IsVisible = false;
            }
        }

        catch { }
    }

    private void Get()
    {
        using var context = new DemoContext();

        var allRooms =  context.Rooms.Include(x => x.Type).Include(x => x.Amenities).ToList();

        switch (CapBox.SelectedIndex)
        {
            case 0:
                allRooms = allRooms.OrderBy(x => x.Capacity).ToList();
                break;
            case 1:
                allRooms = allRooms.OrderByDescending(x => x.Capacity).ToList();
                break;
        }

        switch (HourCostBox.SelectedIndex)
        {
            case 0:
                allRooms = allRooms.OrderBy(x => x.HourlyCost).ToList();
                break;
            case 1:
                allRooms = allRooms.OrderByDescending(x => x.HourlyCost).ToList();
                break;
        }

        if (TypeBox.SelectedIndex > 0 && TypeBox.SelectedItem != null)
        {
            var selectedType = TypeBox.SelectedItem.ToString();
            allRooms = allRooms.Where(x => x.Type.Name == selectedType).ToList();
        }

        if (InstrBox.SelectedIndex > 0 && InstrBox.SelectedItem != null)
        {
            var selectedAmenity = InstrBox.SelectedItem.ToString();
            allRooms = allRooms.Where(x => x.Amenities.Any(a => a.Name == selectedAmenity)).ToList();
        }

        if (PriceRangeBox.SelectedIndex >= 0)
        {
            switch (PriceRangeBox.SelectedIndex)
            {
                case 0:
                    allRooms = allRooms.Where(x => x.HourlyCost >= 0 && x.HourlyCost <= 700).ToList();
                    break;
                case 1: 
                    allRooms = allRooms.Where(x => x.HourlyCost > 700 && x.HourlyCost <= 2000).ToList();
                    break;
                case 2:
                    allRooms = allRooms.Where(x => x.HourlyCost > 2000).ToList();
                    break;
            }
        }

        if (!string.IsNullOrEmpty(SearchBox.Text))
        {
            try
            {
                var searchText = SearchBox.Text.ToLower();
                allRooms = allRooms.Where(x => x.Name.ToLower().Contains(searchText) || x.Type.Name.ToLower().Contains(searchText) || x.Amenities.Any(a => a.Name.ToLower().Contains(searchText)) || (x.Description != null && x.Description.ToLower().Contains(searchText))).ToList();
            }
            catch { }
        }


        RoomsBox.ItemsSource = allRooms;
    }

    private void LoadTypeBox()
    {
        using var context = new DemoContext();

        var allTypes = context.RoomTypes.Select(x => x.Name).ToList();

        allTypes.Add("Все типы");

        TypeBox.ItemsSource = allTypes.OrderByDescending(x => x == "Все типы");
        TypeBox.SelectedIndex = 0;
    }

    private void LoadInstrBox()
    {
        using var context = new DemoContext();

        var allAmenities = context.Amenities.Select(x => x.Name).ToList();

        allAmenities.Add("Любое оснащение");

        InstrBox.ItemsSource = allAmenities.OrderByDescending(x => x == "Любое оснащение");
        InstrBox.SelectedIndex = 0;
    }


    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        Get();
    }

    private void CapBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void HourCostBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void TypeBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void InstrBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void PriceRangeBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void Exit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var main = new MainWindow();
        main.Show();
        this.Close();
    }

    private void Add_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var add = new AddEditRoomsWindow(_user);
        add.Show();
        this.Close();
    }

    private void Booking_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var bookings = new BookingsWindow(_user);
        bookings.Show();
        this.Close();
    }

    private async void RoomsBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        try
        {
            if (RoomsBox.SelectedItem is Room room)
            {
                var edit = new AddEditRoomsWindow(_user, room);
                edit.Show();
                this.Close();

            }
        }
        catch(Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }
}