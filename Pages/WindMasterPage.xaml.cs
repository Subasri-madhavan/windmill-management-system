namespace DevEnvironment1.DeveloperScripts
{
    using Microsoft.Data.Sqlite;
    using Microsoft.UI.Xaml;
    using Microsoft.UI.Xaml.Controls;
    using Microsoft.UI.Xaml.Input;
    using Microsoft.UI.Xaml.Media;
    using Microsoft.UI.Xaml.Media.Animation;
    using Microsoft.UI.Xaml.Media.Imaging;
    using System;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Threading.Tasks;
    using Windows.Storage;
    using Windows.Storage.FileProperties;
    using Windows.Storage.Pickers;
    using WinRT.Interop;

    /// <summary>
    /// Defines the <see cref="WorkAround" />
    /// </summary>
    public sealed partial class WorkAround : Page
    {
        // Flag to track if we're processing a click

        /// <summary>
        /// Defines the _isProcessingClick
        /// </summary>
        private bool _isProcessingClick = false;

        /// <summary>
        /// Defines the dbPath
        /// </summary>
        private string dbPath = @"C:\Users\subad\OneDrive\Documents\NeuralMemory.db";

        /// <summary>
        /// Defines the WindList
        /// </summary>
        private ObservableCollection<WindMasterModel> WindList
            = new ObservableCollection<WindMasterModel>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkAround"/> class.
        /// </summary>
        public WorkAround()
        {
            this.InitializeComponent();
            LoadComboBoxes();
            DateOfCalibration.Date = DateTimeOffset.Now;
            DateOfOriginal.Date = DateTimeOffset.Now;
            WindMasterListView.ItemsSource = WindList;
            LoadWindData();
        }

        /// <summary>
        /// The register_PointerEntered
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PointerRoutedEventArgs"/></param>
        private void register_PointerEntered(object sender, PointerRoutedEventArgs e) => AnimateButton(1.10);

        /// <summary>
        /// The register_PointerExited
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PointerRoutedEventArgs"/></param>
        private void register_PointerExited(object sender, PointerRoutedEventArgs e) => AnimateButton(1.0);

        /// <summary>
        /// The AnimateButton
        /// </summary>
        /// <param name="scale">The scale<see cref="double"/></param>
        private void AnimateButton(double scale)
        {
            if (register.RenderTransform is not ScaleTransform st)
            {
                st = new ScaleTransform { ScaleX = 1, ScaleY = 1 };
                register.RenderTransform = st;
                register.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
            }

            var ax = new DoubleAnimation { To = scale, Duration = new Duration(TimeSpan.FromMilliseconds(120)) };
            var ay = new DoubleAnimation { To = scale, Duration = new Duration(TimeSpan.FromMilliseconds(120)) };

            Storyboard.SetTarget(ax, st);
            Storyboard.SetTarget(ay, st);
            Storyboard.SetTargetProperty(ax, "ScaleX");
            Storyboard.SetTargetProperty(ay, "ScaleY");

            var sb = new Storyboard();
            sb.Children.Add(ax);
            sb.Children.Add(ay);
            sb.Begin();
        }

        /// <summary>
        /// The SearchTextBox_TextChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="TextChangedEventArgs"/></param>
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = SearchTextBox.Text.ToLower();

            var filtered = WindList
                .Where(x =>
                    (x.NameOfWtg?.ToLower().Contains(keyword) ?? false) ||
                    (x.HtscNo?.ToLower().Contains(keyword) ?? false) ||
                    (x.Location?.ToLower().Contains(keyword) ?? false))
                .ToList();

            WindMasterListView.ItemsSource = filtered;

            NoMatchesText.Visibility =
                filtered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// The LoadComboBoxes
        /// </summary>
        private void LoadComboBoxes()
        {
            // WTG Use
            WtgUseCombo.Items.Add("Captive");
            WtgUseCombo.Items.Add("Third Party");
            WtgUseCombo.Items.Add("Group Captive");

            // Make of WTG
            MakeOfTheWtgCombo.Items.Add("Suzlon");
            MakeOfTheWtgCombo.Items.Add("Vestas");
            MakeOfTheWtgCombo.Items.Add("Gamesa");

            // Model
            ModelWtgCombo.Items.Add("S88");
            ModelWtgCombo.Items.Add("V90");
            ModelWtgCombo.Items.Add("G114");

            // Capacity
            CapacityOfTheWtgCombo.Items.Add("250 KW");
            CapacityOfTheWtgCombo.Items.Add("500 KW");
            CapacityOfTheWtgCombo.Items.Add("1 MW");
            CapacityOfTheWtgCombo.Items.Add("2 MW");

            // Tower Type
            TowerTypeCombo.Items.Add("Tubular");
            TowerTypeCombo.Items.Add("Lattice");

            // Meter Type
            MeterAndTypeCombo.Items.Add("Secure Elite");
            MeterAndTypeCombo.Items.Add("L&T");
            MeterAndTypeCombo.Items.Add("Genus");

            // Feeder Capacity
            FeederCapacityCombo.Items.Add("11 KV");
            FeederCapacityCombo.Items.Add("22 KV");
            FeederCapacityCombo.Items.Add("33 KV");

            // AMC Details
            AmcCombo.Items.Add("With OEM");
            AmcCombo.Items.Add("Third Party AMC");
            AmcCombo.Items.Add("No AMC");

            // Manual / Scale
            manualCombo.Items.Add("Manual");
            manualCombo.Items.Add("Scale");
        }

        /// <summary>
        /// The ClearAllFields
        /// </summary>
        private void ClearAllFields()
        {
            // TextBoxes
            NameOfWtg.Text = "";
            HTSCNo.Text = "";
            Location.Text = "";
            WtgGpsCoordinate.Text = "";
            WtgLocation.Text = "";
            MultiplicationFactor.Text = "";
            HubHeight.Text = "";
            RotorDiameter.Text = "";
            NoOfBlades.Text = "";
            MeterSerialNo.Text = "";
            ConnectedSubstation.Text = "";
            SubstationType.Text = "";
            NameOfTheFeeder.Text = "";
            FeederType.Text = "";

            // ComboBoxes
            WtgUseCombo.SelectedIndex = -1;
            MakeOfTheWtgCombo.SelectedIndex = -1;
            ModelWtgCombo.SelectedIndex = -1;
            CapacityOfTheWtgCombo.SelectedIndex = -1;
            TowerTypeCombo.SelectedIndex = -1;
            MeterAndTypeCombo.SelectedIndex = -1;
            FeederCapacityCombo.SelectedIndex = -1;
            AmcCombo.SelectedIndex = -1;
            manualCombo.SelectedIndex = -1;

            // Radio Buttons
            rec.IsChecked = false;
            nonRec.IsChecked = false;
            yes.IsChecked = false;
            no.IsChecked = false;

            // Dates
            DateOfCalibration.Date = DateTimeOffset.Now;
            DateOfOriginal.Date = DateTimeOffset.Now;

            // File uploader reset
            UploadText.Text = "Click to Upload a File Here";
            FileSizeText.Visibility = Visibility.Collapsed;
            FileIcon.Visibility = Visibility.Collapsed;
            Uploader.BorderBrush = new SolidColorBrush(Microsoft.UI.Colors.Gray);
        }

        // ================= UPLOADER POINTER PRESSED =================

        /// <summary>
        /// The Uploader_PointerPressed
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PointerRoutedEventArgs"/></param>
        private void Uploader_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            // Mark the event as handled to prevent scrolling
            e.Handled = true;

            // Capture the pointer to ensure we get all events
            (sender as Border)?.CapturePointer(e.Pointer);
        }

        // ================= UPLOADER POINTER RELEASED =================

        /// <summary>
        /// The Uploader_PointerReleased
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PointerRoutedEventArgs"/></param>
        private void Uploader_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            // Release the pointer capture
            (sender as Border)?.ReleasePointerCapture(e.Pointer);
            e.Handled = true;
        }

        // ================= UPLOADER TAPPED =================

        /// <summary>
        /// The Uploader_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="TappedRoutedEventArgs"/></param>
        private async void Uploader_Tapped(object sender, TappedRoutedEventArgs e)
        {
            // Prevent multiple simultaneous clicks
            if (_isProcessingClick)
                return;

            try
            {
                _isProcessingClick = true;
                e.Handled = true; // This prevents the ScrollViewer from moving

                // Small delay to ensure UI events are processed
                await Task.Delay(50);

                await PickFileAsync();
            }
            finally
            {
                _isProcessingClick = false;
            }
        }

        // ================= FILE PICKER =================

        /// <summary>
        /// The PickFileAsync
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        private async Task PickFileAsync()
        {
            try
            {
                var picker = new FileOpenPicker();
                var hwnd = WindowNative.GetWindowHandle(App.MainWindow);
                InitializeWithWindow.Initialize(picker, hwnd);

                picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
                picker.FileTypeFilter.Add("*");

                StorageFile file = await picker.PickSingleFileAsync();

                if (file != null)
                {
                    await ProcessFileAsync(file);
                }
            }
            catch (Exception ex)
            {
                // Handle any errors
                UploadText.Text = "Error selecting file";
            }
        }

        /// <summary>
        /// The ProcessFileAsync
        /// </summary>
        /// <param name="file">The file<see cref="StorageFile"/></param>
        /// <returns>The <see cref="Task"/></returns>
        private async Task ProcessFileAsync(StorageFile file)
        {
            try
            {
                StorageFolder localFolder = ApplicationData.Current.LocalFolder;

                StorageFile copiedFile = await file.CopyAsync(
                    localFolder,
                    file.Name,
                    NameCollisionOption.ReplaceExisting);

                Uploader.BorderBrush = new SolidColorBrush(Microsoft.UI.Colors.Green);
                UploadText.Text = copiedFile.Name;

                var properties = await copiedFile.GetBasicPropertiesAsync();
                FileSizeText.Text = FormatFileSize(properties.Size);
                FileSizeText.Visibility = Visibility.Visible;

                try
                {
                    var thumbnail = await copiedFile.GetThumbnailAsync(ThumbnailMode.SingleItem);
                    if (thumbnail != null)
                    {
                        BitmapImage bitmap = new BitmapImage();
                        await bitmap.SetSourceAsync(thumbnail);
                        FileIcon.Source = bitmap;
                        FileIcon.Visibility = Visibility.Visible;
                    }
                }
                catch
                {
                    // If thumbnail fails, just hide the image
                    FileIcon.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                UploadText.Text = "Error processing file";
            }
        }

        // ================= FORMAT FILE SIZE =================

        /// <summary>
        /// The FormatFileSize
        /// </summary>
        /// <param name="bytes">The bytes<see cref="ulong"/></param>
        /// <returns>The <see cref="string"/></returns>
        private string FormatFileSize(ulong bytes)
        {
            double size = bytes;
            string[] units = { "B", "KB", "MB", "GB" };
            int unitIndex = 0;

            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }

            return $"{size:0.##} {units[unitIndex]}";
        }

        // ================= REGISTER BUTTON =================

        /// <summary>
        /// The register_Click
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="RoutedEventArgs"/></param>
        private void register_Click(object sender, RoutedEventArgs e)
        {
            InsertWindData();
            LoadWindData();
            ClearAllFields();
        }

        /// <summary>
        /// The InsertWindData
        /// </summary>
        private void InsertWindData()
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            string query = @"
        INSERT INTO wind_master_details (
            name_of_wtg, htsc_no, location,
            wtg_use, wtg_gps_coordinate, wtg_location,
            multiplication_factor, make_of_the_wtg, model_wtg,
            capacity_of_the_wtg, tower_type, hub_height,
            rotor_diameter, no_of_blades, meter_and_type,
            meter_serial_no, date_of_calibration, date_of_original,
            connected_substation, substation_type, name_of_the_feeder,
            feeder_capacity, feeder_type, amc_details,
            type, scada_connectivity, manual_or_scale
        )
        VALUES (
            @name_of_wtg, @htsc_no, @location,
            @wtg_use, @wtg_gps_coordinate, @wtg_location,
            @multiplication_factor, @make_of_the_wtg, @model_wtg,
            @capacity_of_the_wtg, @tower_type, @hub_height,
            @rotor_diameter, @no_of_blades, @meter_and_type,
            @meter_serial_no, @date_of_calibration, @date_of_original,
            @connected_substation, @substation_type, @name_of_the_feeder,
            @feeder_capacity, @feeder_type, @amc_details,
            @type, @scada_connectivity, @manual_or_scale
        );";

            using var cmd = new SqliteCommand(query, connection);

            cmd.Parameters.AddWithValue("@name_of_wtg", NameOfWtg.Text);
            cmd.Parameters.AddWithValue("@htsc_no", HTSCNo.Text);
            cmd.Parameters.AddWithValue("@location", Location.Text);

            cmd.Parameters.AddWithValue("@wtg_use", WtgUseCombo.SelectedItem?.ToString() ?? "");
            cmd.Parameters.AddWithValue("@wtg_gps_coordinate", WtgGpsCoordinate.Text);
            cmd.Parameters.AddWithValue("@wtg_location", WtgLocation.Text);

            cmd.Parameters.AddWithValue("@multiplication_factor", MultiplicationFactor.Text);
            cmd.Parameters.AddWithValue("@make_of_the_wtg", MakeOfTheWtgCombo.SelectedItem?.ToString() ?? "");
            cmd.Parameters.AddWithValue("@model_wtg", ModelWtgCombo.SelectedItem?.ToString() ?? "");

            cmd.Parameters.AddWithValue("@capacity_of_the_wtg", CapacityOfTheWtgCombo.SelectedItem?.ToString() ?? "");
            cmd.Parameters.AddWithValue("@tower_type", TowerTypeCombo.SelectedItem?.ToString() ?? "");
            cmd.Parameters.AddWithValue("@hub_height", HubHeight.Text);

            cmd.Parameters.AddWithValue("@rotor_diameter", RotorDiameter.Text);
            cmd.Parameters.AddWithValue("@no_of_blades", NoOfBlades.Text);
            cmd.Parameters.AddWithValue("@meter_and_type", MeterAndTypeCombo.SelectedItem?.ToString() ?? "");

            cmd.Parameters.AddWithValue("@meter_serial_no", MeterSerialNo.Text);

            cmd.Parameters.AddWithValue("@date_of_calibration",
                DateOfCalibration.Date?.ToString("yyyy-MM-dd") ?? "");

            cmd.Parameters.AddWithValue("@date_of_original",
                DateOfOriginal.Date?.ToString("yyyy-MM-dd") ?? "");

            cmd.Parameters.AddWithValue("@connected_substation", ConnectedSubstation.Text);
            cmd.Parameters.AddWithValue("@substation_type", SubstationType.Text);
            cmd.Parameters.AddWithValue("@name_of_the_feeder", NameOfTheFeeder.Text);

            cmd.Parameters.AddWithValue("@feeder_capacity", FeederCapacityCombo.SelectedItem?.ToString() ?? "");
            cmd.Parameters.AddWithValue("@feeder_type", FeederType.Text);
            cmd.Parameters.AddWithValue("@amc_details", AmcCombo.SelectedItem?.ToString() ?? "");

            cmd.Parameters.AddWithValue("@type",
                rec.IsChecked == true ? "REC" :
                nonRec.IsChecked == true ? "Non REC" : "");

            cmd.Parameters.AddWithValue("@scada_connectivity",
                yes.IsChecked == true ? "Yes" :
                no.IsChecked == true ? "No" : "");

            cmd.Parameters.AddWithValue("@manual_or_scale",
                manualCombo.SelectedItem?.ToString() ?? "");

            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// The LoadWindData
        /// </summary>
        private void LoadWindData()
        {
            WindList.Clear();

            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            using var cmd = new SqliteCommand(
                "SELECT * FROM wind_master_details ORDER BY counti DESC",
                connection);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                WindList.Add(new WindMasterModel
                {
                    NameOfWtg = reader["name_of_wtg"]?.ToString(),
                    HtscNo = reader["htsc_no"]?.ToString(),
                    Location = reader["location"]?.ToString(),
                    Capacity = reader["capacity_of_the_wtg"]?.ToString(),
                    WtgUse = reader["wtg_use"]?.ToString()
                });
            }
        }
    }

    /// <summary>
    /// Defines the <see cref="WindMasterModel" />
    /// </summary>
    public class WindMasterModel
    {
        /// <summary>
        /// Gets or sets the NameOfWtg
        /// </summary>
        public string NameOfWtg { get; set; }

        /// <summary>
        /// Gets or sets the HtscNo
        /// </summary>
        public string HtscNo { get; set; }

        /// <summary>
        /// Gets or sets the Location
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the Capacity
        /// </summary>
        public string Capacity { get; set; }

        /// <summary>
        /// Gets or sets the WtgUse
        /// </summary>
        public string WtgUse { get; set; }
    }

}


