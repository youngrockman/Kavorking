using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using MsBox.Avalonia;
using Kavorking.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kavorking;

public partial class AddEditRoomsWindow : Window
{
    string imageName = Guid.NewGuid().ToString("N") + ".png";
    private User _user;
    private Room _room;

    public AddEditRoomsWindow()
    {
        InitializeComponent();
    }

    public AddEditRoomsWindow(Models.User user, Room room)
    {
        InitializeComponent();
        _user = user;
        _room = room;
        DataContext = _room;
        AddBut.IsVisible = false;
        EditBut.IsVisible = true;
        DeleteBut.IsVisible = true;
        TypeBox.SelectedItem = _room.Type.Name;
        IdBox.IsVisible = true;
        IdBox.IsEnabled = false;
        IdText.IsVisible = true;
        try
        {
            if (_room.PhotoPath == null)
            {
                ImageBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "Images/logo.png");
            }
            ImageBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/" + _room.PhotoPath);
        }
        catch
        {
            ImageBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "Images/logo.png");
        }
        LoadTypes();
        LoadAmenities();
        LoadSelectedAmenities();
    }

    public AddEditRoomsWindow(Models.User user)
    {
        InitializeComponent();
        _user = user;
        DataContext = new Room();
        AddBut.IsVisible = true;
        LoadTypes();
        LoadAmenities();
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
            using var context = new DemoContext();
            var newRoom = DataContext as Room;

            if (string.IsNullOrEmpty(NameBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле названия пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(CapacityBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле вместимости пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(HourlyCostBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле стоимости пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(MinHoursBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле мин. времени пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DescriptionBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле описания пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            int.TryParse(CapacityBox.Text, out int capacity);
            decimal.TryParse(HourlyCostBox.Text, out decimal cost);
            int.TryParse(MinHoursBox.Text, out int minHours);
            int.TryParse(DiscountBox.Text, out int discount);

            if (TypeBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Тип помещения не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (capacity < 1)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Вместимость должна быть не менее 1", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (cost < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Стоимость не может быть отрицательной", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (minHours < 1)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Мин. время должно быть не менее 1 часа", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (discount < 0 || discount > 100)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Скидка должна быть от 0 до 100%", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (ImageBox.Source == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Изображение не выбрано", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            newRoom.TypeId = context.RoomTypes.FirstOrDefault(x=>x.Name == TypeBox.SelectedItem.ToString()).Id;
            newRoom.PhotoPath = imageName;

            var selectedAmenityIds = AmenitiesBox.ItemsSource.Cast<CheckBox>().Where(cb => cb.IsChecked == true).Select(cb => (cb.DataContext as Amenity)?.Id).Where(id => id.HasValue).Select(id => id.Value).ToList();

            var selectedAmenities = context.Amenities.Where(a => selectedAmenityIds.Contains(a.Id)).ToList();

            foreach (var amenity in selectedAmenities)
            {
                newRoom.Amenities.Add(amenity);
            }

            context.Rooms.Add(newRoom);
            context.SaveChanges();

            var catalog = new Catalog(_user);
            catalog.Show();
            this.Close();
            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Помещение добавлено", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await suc.ShowAsync();
        }
        catch (Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }

    private async void Edit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            using var context = new DemoContext();

            if (string.IsNullOrEmpty(NameBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле названия пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(CapacityBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле вместимости пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(HourlyCostBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле стоимости пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(MinHoursBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле мин. времени пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DescriptionBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле описания пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            int.TryParse(CapacityBox.Text, out int capacity);
            decimal.TryParse(HourlyCostBox.Text, out decimal cost);
            int.TryParse(MinHoursBox.Text, out int minHours);
            int.TryParse(DiscountBox.Text, out int discount);

            if (TypeBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Тип помещения не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (capacity < 1)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Вместимость должна быть не менее 1", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (cost < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Стоимость не может быть отрицательной", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (minHours < 1)
            if (minHours < 1)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Мин. время должно быть не менее 1 часа", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (discount < 0 || discount > 100)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Скидка должна быть от 0 до 100%", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (ImageBox.Source == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Изображение не выбрано", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            var roomToUpdate = context.Rooms.Include(r => r.Amenities).FirstOrDefault(r => r.Id == _room.Id);

            if (roomToUpdate == null) return;
            roomToUpdate.Name = _room.Name;
            roomToUpdate.Capacity = _room.Capacity;
            roomToUpdate.HourlyCost = _room.HourlyCost;
            roomToUpdate.MinBookingHours = _room.MinBookingHours;
            roomToUpdate.Discount = _room.Discount;
            roomToUpdate.Description = _room.Description;
            roomToUpdate.TypeId = context.RoomTypes.FirstOrDefault(x => x.Name == TypeBox.SelectedItem.ToString()).Id;
            roomToUpdate.PhotoPath = imageName;

            var selectedAmenityIds = AmenitiesBox.ItemsSource?.Cast<CheckBox>().Where(cb => cb.IsChecked == true).Select(cb => (cb.DataContext as Amenity)?.Id).Where(id => id.HasValue).Select(id => id.Value).ToList();
            
            roomToUpdate.Amenities.Clear();
            if (selectedAmenityIds.Any())
            {
                var amenitiesToAdd = context.Amenities.Where(a => selectedAmenityIds.Contains(a.Id)).ToList();
                
                foreach (var amenity in amenitiesToAdd)
                {
                    roomToUpdate.Amenities.Add(amenity);
                }
            }

            context.SaveChanges();

            var catalog = new Catalog(_user);
            catalog.Show();
            this.Close();
            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Помещение обновлено", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await suc.ShowAsync();
        }
        catch (Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }

    private async void AddImage_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            var topLevel = TopLevel.GetTopLevel(this);

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Выберите изображение",
                FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
            });

            if (files.Count == 0) return;
            var file = files[0];

            ImageBox.Source = new Bitmap(file.Path.LocalPath);
            var targetPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imageName);

            if (_room != null && !string.IsNullOrEmpty(_room.PhotoPath))
            {
                var oldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _room.PhotoPath);
                if (File.Exists(oldPath) && oldPath != targetPath)
                {
                    File.Delete(oldPath);
                }
            }

            File.Copy(file.Path.LocalPath, targetPath, true);
        }
        catch { }
    }

    private async void Delete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            using var context = new DemoContext();

            if (_room != null)
            {
                var hasBookings = context.Bookings.Any(b => b.RoomId == _room.Id);

                if (hasBookings)
                {
                    var warning = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Нельзя удалить помещение с активными бронированиями", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Warning);
                    await warning.ShowAsync();
                    return;
                }

                var a = MessageBoxManager.GetMessageBoxStandard("Уведомление", "Вы действительно хотите удалить помещение?", MsBox.Avalonia.Enums.ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Question);
                var b = await a.ShowAsync();

                if (b == MsBox.Avalonia.Enums.ButtonResult.Yes)
                {
                    context.Rooms.Remove(_room);
                    context.SaveChanges();

                    if (!string.IsNullOrEmpty(_room.PhotoPath))
                    {
                        var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _room.PhotoPath);
                        if (File.Exists(fullPath))
                        {
                            File.Delete(fullPath);
                        }
                    }

                    var catalog = new Catalog(_user);
                    catalog.Show();
                    this.Close();
                    var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Помещение удалено", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                    await suc.ShowAsync();
                }
            }
        }
        catch (Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }

    private void LoadTypes()
    {
        using var context = new DemoContext();
        var allTypes = context.RoomTypes.Select(x=>x.Name).ToList();
        TypeBox.ItemsSource = allTypes;
    }

    private void LoadAmenities()
    {
        using var context = new DemoContext();
        var allAmenities = context.Amenities.ToList();

        var checkBoxes = new List<CheckBox>();
        foreach (var amenity in allAmenities)
        {
            checkBoxes.Add(new CheckBox
            {
                Content = amenity.Name,
                DataContext = amenity,
                Margin = new Avalonia.Thickness(1)
            });
        }
        AmenitiesBox.ItemsSource = checkBoxes;
    }

    private void LoadSelectedAmenities()
    {
        if (_room?.Amenities == null) return;

        var selectedIds = _room.Amenities.Select(a => a.Id).ToList();
        var checkBoxes = AmenitiesBox.ItemsSource?.Cast<CheckBox>().ToList();

        if (checkBoxes != null)
        {
            foreach (var cb in checkBoxes)
            {
                var amenity = cb.DataContext as Amenity;
                if (amenity != null && selectedIds.Contains(amenity.Id))
                {
                    cb.IsChecked = true;
                }
            }
        }
    }
}