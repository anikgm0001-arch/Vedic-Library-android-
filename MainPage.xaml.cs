
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.IO;

namespace vedic_hbr;

public partial class MainPage : ContentPage
{
    List<string> allItems = new List<string>
    {
        "📖 Rigveda",
        "📖 Samaveda",
        "📖 Yajurveda",
        "📖 Atharvaveda"

    };

    public MainPage()
    {
        InitializeComponent();

        resultList.ItemsSource = allItems;
    }

    // 🔍 Search
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string keyword = e.NewTextValue ?? "";

        var filtered = allItems
            .Where(x => x != null && x.ToLower().Contains(keyword.ToLower()))
            .ToList();

        resultList.ItemsSource = filtered;
    }

    // 📄 Open PDF
    private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem == null)
            return;

        string fileName = "";

        switch (e.SelectedItem.ToString())
        {
            case "📖 Rigveda":
                fileName = "rigveda.pdf";
                break;
            case "📖 Samaveda":
                fileName = "samveda.pdf";
                break;
            case "📖 Yajurveda":
                fileName = "yajurveda.pdf";
                break;
            case "📖 Atharvaveda":
                fileName = "atharvaveda.pdf";
                break;
        }

        try
        {
            // 🔥 STEP 1: SHOW overlay
            loadingOverlay.IsVisible = true;

            // 🔥 IMPORTANT
            await Task.Delay(100);

            // 📦 load from package
            var fileStream = await FileSystem.OpenAppPackageFileAsync(fileName);

            string tempPath = Path.Combine(FileSystem.CacheDirectory, fileName);

            // overwrite safely
            if (File.Exists(tempPath))
                File.Delete(tempPath);

            using (var newFile = File.OpenWrite(tempPath))
            {
                await fileStream.CopyToAsync(newFile);
            }

            // 🔥 always open fresh stream
            var stream = File.OpenRead(tempPath);

            pdfViewer.LoadDocument(stream);

            // UI switch
            resultList.IsVisible = false;
            pdfViewer.IsVisible = true;
            // 🔥 ADD THESE
            
            searchBar.IsVisible = false;
            mantraBox.IsVisible = false;
           
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            // 🔥 HIDE LOADING
            loadingOverlay.IsVisible = false;
        }

        resultList.SelectedItem = null;
    }
    protected override bool OnBackButtonPressed()
    {
        // যদি PDF open থাকে
        if (pdfViewer.IsVisible)
        {
            pdfViewer.IsVisible = false;
            resultList.IsVisible = true;
            // 🔥 ADD THESE
           
            searchBar.IsVisible = true;
            mantraBox.IsVisible = true;
            


            pdfViewer.UnloadDocument(); // 🔥 important (memory clear)

            return true; // default back stop
        }

        return base.OnBackButtonPressed();
    }
}