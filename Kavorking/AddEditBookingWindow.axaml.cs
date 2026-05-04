using Avalonia.Controls;
using Kavorking.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System;
using System.Linq;

namespace Kavorking;

public partial class AddEditBookingWindow : Window
{
    private User _user;
    private Booking _booking;

    public AddEditBookingWindow()
    {
        InitializeComponent();
    }

    public AddEditBookingWindow(User user)
    {
        InitializeComponent();
        _user = user;
        DataContext = new Booking();
        LoadData();
        AddBut.IsVisible = true;
        EditBut.IsVisible = false;
    }

    public AddEditBookingWindow(User user, Booking booking)
    {
        InitializeComponent();
        _user = user;
        _booking = booking;
        DataContext = _booking;
        LoadData();
        LoadBooking();
        AddBut.IsVisible = false;
        EditBut.IsVisible = true;
    }

    private void LoadData()
    {
        using var ctx = new DemoContext();

        var clients = ctx.Users.Where(x => x.RoleId == 1).Select(x => x.FullName).ToList();
        ClientBox.ItemsSource = clients;

        var rooms = ctx.Rooms.Select(x => x.Name).ToList();
        RoomBox.ItemsSource = rooms;

        var statuses = ctx.BookingStatuses.Select(x => x.Name).ToList();
        StatusBox.ItemsSource = statuses;

        var services = ctx.AdditionalServices.Select(x => x.Name).ToList();
        ServicesBox.ItemsSource = services;
    }

    private void LoadBooking()
    {
        try
        {
            using var ctx = new DemoContext();

            var client = ctx.Users.FirstOrDefault(x => x.Id == _booking.ClientId);
            ClientBox.SelectedItem = client.FullName;

            var room = ctx.Rooms.FirstOrDefault(x => x.Id == _booking.RoomId);
            RoomBox.SelectedItem = room.Name;

            var startDateTime = new DateTime(_booking.StartTime.Year, _booking.StartTime.Month, _booking.StartTime.Day, _booking.StartTime.Hour, _booking.StartTime.Minute, _booking.StartTime.Second);
            StartBox.SelectedDate = new DateTimeOffset(startDateTime, TimeSpan.Zero);
            TimeBox.SelectedTime = _booking.StartTime.TimeOfDay;
            DurationBox.Text = _booking.DurationHours.ToString();

            var status = ctx.BookingStatuses.FirstOrDefault(x => x.Id == _booking.StatusId);
            StatusBox.SelectedItem = status?.Name;

            var firstService = _booking.Services.FirstOrDefault();
            ServicesBox.SelectedItem = firstService.Name;
        }
        catch (Exception ex) { }
    }

    private void Back_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var catalog = new Catalog(_user);
        catalog.Show();
        this.Close();
    }

    private async void Add_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            using var ctx = new DemoContext();
            var newBooking = DataContext as Booking;

            if (ClientBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Клиент не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (RoomBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Помещение не выбрано", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DurationBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Длительность не указана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (StatusBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Статус не указан", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if(ServicesBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Дополнительный сервис не указан", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            var duration = decimal.Parse(DurationBox.Text);

            if (duration <= 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Длительность должна быть больше 0", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            var clientName = ClientBox.SelectedItem.ToString();
            var clientId = ctx.Users.FirstOrDefault(x => x.FullName == clientName).Id;

            var roomName = RoomBox.SelectedItem.ToString();
            var roomId = ctx.Rooms.FirstOrDefault(x => x.Name == roomName).Id;

            var selectedDate = StartBox.SelectedDate ?? new DateTimeOffset(DateTime.Today, TimeSpan.Zero);
            var startTime = TimeBox.SelectedTime ?? TimeSpan.Zero;
            var start = selectedDate.DateTime.Add(startTime);

            var end = start.AddHours((double)duration);

            var errorDate = ctx.Bookings.Any(x =>x.RoomId == roomId &&x.StatusId != 3 && start < x.StartTime.AddHours((double)x.DurationHours) && end > x.StartTime);

            if (errorDate)
            {
                var warning = MessageBoxManager.GetMessageBoxStandard("Конфликт", "Помещение занято в это время", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Warning);
                await warning.ShowAsync();
                return;
            }

            var statusName = StatusBox.SelectedItem.ToString();
            var statusId = ctx.BookingStatuses.First(x => x.Name == statusName).Id;

            newBooking.ClientId = clientId;
            newBooking.RoomId = roomId;
            newBooking.StartTime = start;
            newBooking.DurationHours = duration;
            newBooking.StatusId = statusId;
            newBooking.CreatedAt = DateOnly.FromDateTime(DateTime.Today);
            var serviceName = ServicesBox.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(serviceName))
            {
                var service = ctx.AdditionalServices.First(x => x.Name == serviceName);
                newBooking.Services.Add(service);
            }

            ctx.Bookings.Add(newBooking);
            ctx.SaveChanges();

            var bookWin = new BookingsWindow(_user);
            bookWin.Show();
            this.Close();

            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Бронирование добавлено", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await suc.ShowAsync();
        }
        catch (Exception ex)
        {
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.Message, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }

    private async void Edit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            using var ctx = new DemoContext();

            if (ClientBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Клиент не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (RoomBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Помещение не выбрано", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DurationBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Длительность не указана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            var duration = decimal.Parse(DurationBox.Text);

            if (duration <= 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Длительность должна быть больше 0", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (StatusBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Статус не указан", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (ServicesBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Дополнительный сервис не указан", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            var clientName = ClientBox.SelectedItem.ToString();
            var clientId = ctx.Users.FirstOrDefault(x => x.FullName == clientName).Id;

            var roomName = RoomBox.SelectedItem.ToString();
            var roomId = ctx.Rooms.FirstOrDefault(x => x.Name == roomName).Id;

            var selectedDate = StartBox.SelectedDate ?? new DateTimeOffset(DateTime.Today, TimeSpan.Zero);
            var startTime = TimeBox.SelectedTime ?? TimeSpan.Zero;
            var start = selectedDate.DateTime.Add(startTime);

            var end = start.AddHours((double)duration);

            var conflict = ctx.Bookings.Where(x => x.RoomId == roomId && x.StatusId != 3).Where(x => x.Id != _booking.Id);

            var errorDate = conflict.Any(x => start < x.StartTime.AddHours((double)x.DurationHours) && end > x.StartTime);

            if (errorDate)
            {
                var warning = MessageBoxManager.GetMessageBoxStandard("Конфликт", "Помещение занято в это время", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Warning);
                await warning.ShowAsync();
                return;
            }

            var statusName = StatusBox.SelectedItem?.ToString();
            var statusId = ctx.BookingStatuses.First(x => x.Name == statusName).Id;

            var booking = ctx.Bookings.Include(x => x.Services).FirstOrDefault(x => x.Id == _booking.Id);

            booking.ClientId = clientId;
            booking.RoomId = roomId;
            booking.StartTime = start;
            booking.DurationHours = duration;
            booking.StatusId = statusId;
            booking.Services.Clear();
            var serviceName = ServicesBox.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(serviceName))
            {
                var service = ctx.AdditionalServices.FirstOrDefault(x => x.Name == serviceName);
                booking.Services.Add(service);
            }

            ctx.SaveChanges();

            var bookWin = new BookingsWindow(_user);
            bookWin.Show();
            this.Close();

            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Бронирование обновлено", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await suc.ShowAsync();
        }
        catch (Exception ex)
        {
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.Message, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }
}