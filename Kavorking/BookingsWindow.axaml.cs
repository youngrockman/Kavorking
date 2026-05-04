using Avalonia.Controls;
using Kavorking.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System;
using System.Linq;

namespace Kavorking;

public partial class BookingsWindow : Window
{
    private User _user;
    private Booking _selectedBooking;

    public BookingsWindow()
    {
        InitializeComponent();
    }

    public BookingsWindow(User user)
    {
        InitializeComponent();
        _user = user;
        LoadBoxes();
        Get();
        CheckRoles();
    }

    private void CheckRoles()
    {
        try
        {
            if (_user.RoleId == 2)
            {
                AddBut.IsVisible = false;
                DeleteBut.IsVisible = false;
            }
        }
        catch { }
    }

    private void LoadBoxes()
    {
        using var context = new DemoContext();

        var statuses = context.BookingStatuses.Select(x => x.Name).ToList();
        statuses.Add("Все статусы");
        StatusBox.ItemsSource = statuses.OrderByDescending(x => x == "Все статусы");
        StatusBox.SelectedIndex = 0;

        var clients = context.Users.Where(x => x.RoleId == 1).Select(x => x.FullName).ToList();
        clients.Add("Все клиенты");
        ClientBox.ItemsSource = clients.OrderByDescending(x => x == "Все клиенты");
        ClientBox.SelectedIndex = 0;
    }

    private void Get()
    {
        using var context = new DemoContext();

        var all = context.Bookings.Include(x => x.Client).Include(x => x.Room).Include(x => x.Status).Include(x => x.Services).ToList();

        if (StatusBox.SelectedIndex > 0 && StatusBox.SelectedItem != null)
        {
            var statusName = StatusBox.SelectedItem.ToString();
            all = all.Where(x => x.Status.Name == statusName).ToList();
        }

        if (ClientBox.SelectedIndex > 0 && ClientBox.SelectedItem != null)
        {
            var clientName = ClientBox.SelectedItem.ToString();
            all = all.Where(x => x.Client.FullName == clientName).ToList();
        }

        BookingsBox.ItemsSource = all;
    }

    private void StatusBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void ClientBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void BookingsBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (BookingsBox.SelectedItem is Booking booking)
        {
            _selectedBooking = booking;
        }
    }

    private void Back_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var catalog = new Catalog(_user);
        catalog.Show();
        this.Close();
    }

    private void Add_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var addWindow = new AddEditBookingWindow(_user);
        addWindow.Show();
        this.Close();
    }

    private void Edit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedBooking != null)
        {
            var editWindow = new AddEditBookingWindow(_user, _selectedBooking);
            editWindow.Show();
            this.Close();
        }
    }

    private async void Delete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedBooking == null) return;

        var confirm = MessageBoxManager.GetMessageBoxStandard("Подтверждение", "Удалить бронирование?", MsBox.Avalonia.Enums.ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Question);
        var a = await confirm.ShowAsync();

        if (a == MsBox.Avalonia.Enums.ButtonResult.Yes)
        {
            using var context = new DemoContext();
            context.Bookings.Remove(_selectedBooking);
            context.SaveChanges();

            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Бронирование удалено", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await suc.ShowAsync();

            Get();
        }
    }

    private async void Confirm_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedBooking == null || _selectedBooking.StatusId == 2) return;

        using var context = new DemoContext();
        var booking = context.Bookings.First(x => x.Id == _selectedBooking.Id);
        booking.StatusId = 2;
        context.SaveChanges();

        var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Бронирование подтверждено", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
        await suc.ShowAsync();

        Get();
    }

    private async void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedBooking == null || _selectedBooking.StatusId == 3) return;

        using var context = new DemoContext();
        var booking = context.Bookings.First(x => x.Id == _selectedBooking.Id);
        booking.StatusId = 3;
        context.SaveChanges();

        var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Бронирование отменено", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
        await suc.ShowAsync();

        Get();
    }
}