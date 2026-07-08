namespace DevEnvironment1.DeveloperScripts
{
    using Microsoft.Data.Sqlite;
    using Microsoft.UI.Xaml;
    using Microsoft.UI.Xaml.Controls;
    using Microsoft.UI.Xaml.Input;
    using Microsoft.UI.Xaml.Media;
    using Microsoft.UI.Xaml.Media.Animation;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame
    /// </summary>
    public sealed partial class WorkAround : Page
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkAround"/> class.
        /// </summary>
        public WorkAround()
        {
            InitializeComponent();
            // Consumer Type
            toc.Items.Add("Industrial");
            toc.Items.Add("Commercial");

            // Drawable Voltage
            dv.Items.Add("11");
            dv.Items.Add("22");
            dv.Items.Add("33");
            dv.Items.Add("110");
            dv.Items.Add("230");
        }

        #endregion

        #region Methods

        /// <summary>
        /// The FindVisualChildren
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="depObj">The depObj<see cref="DependencyObject"/></param>
        /// <returns>The <see cref="IEnumerable{T}"/></returns>
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj)
        where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);

                    if (child is T t)
                        yield return t;

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                        yield return childOfChild;
                }
            }
        }

        /// <summary>
        /// The AnimateButton
        /// </summary>
        /// <param name="scale">The scale<see cref="double"/></param>
        private void AnimateButton(double scale)
        {
            if (reg.RenderTransform is not ScaleTransform st)
            {
                st = new ScaleTransform { ScaleX = 1, ScaleY = 1 };
                reg.RenderTransform = st;
                reg.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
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

        //private void ClearAllFields()
        //{
        //    foreach (var child in FindVisualChildren<FrameworkElement>(this))
        //    {
        //        switch (child)
        //        {
        //            case TextBox tb:
        //                tb.Text = "";
        //                break;

        //            case ComboBox cb:
        //                cb.SelectedIndex = -1;
        //                break;

        //            case CheckBox chk:
        //                chk.IsChecked = false;
        //                break;
        //        }
        //    }
        //}

        /// <summary>
        /// The ClearAllFields
        /// </summary>
        private void ClearAllFields()
        {
            nam.Text = "";
            nob.Text = "";
            address.Text = "";
            pan.Text = "";
            contact.Text = "";
            gst.Text = "";
            mail.Text = "";
            htsc.Text = "";
            edc.Text = "";
            sp.Text = "";
            sa.Text = "";
            ra.Text = "";
            Agree.Text = "";
            price.Text = "";
            ap.Text = "";
            at.Text = "";
            ppa.Text = "";

            receivedDateText.Text = "";

            toc.SelectedIndex = -1;
            dv.SelectedIndex = -1;
            scn.SelectedIndex = -1;

            direct.IsChecked = false;
            agent.IsChecked = false;
            om.IsChecked = false;
            tp.IsChecked = false;
        }

        /// <summary>
        /// The contact_BeforeTextChanging
        /// </summary>
        /// <param name="sender">The sender<see cref="TextBox"/></param>
        /// <param name="args">The args<see cref="TextBoxBeforeTextChangingEventArgs"/></param>
        private void contact_BeforeTextChanging(TextBox sender, TextBoxBeforeTextChangingEventArgs args)
        {
            foreach (char n in args.NewText)
            {
                if (!char.IsDigit(n))
                {
                    args.Cancel = true;
                    return;
                }
            }
        }

        /// <summary>
        /// The ra_LostFocus
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="RoutedEventArgs"/></param>
        private void ra_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ra.Text))
            {
                receivedDateText.Text = "Received Date: " + DateTime.Now.ToString("dd-MM-yyyy");
            }
        }

        /// <summary>
        /// The reg_Click
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="RoutedEventArgs"/></param>
        private void reg_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string dbpath = "C:\\Users\\subad\\OneDrive\\Documents\\NeuralMemory.db";
                string connectionstring = $"Data Source={dbpath}";

                using (SqliteConnection con = new SqliteConnection(connectionstring))
                {
                    con.Open();

                    string query = @"
                        INSERT INTO consumer_master (
                            name,
                            natureofbusiness,
                            typeofconsumer,
                            address,
                            pan_number,     
                            contactnumber,
                            gstno,
                            mail,
                            htscno,
                            edc,
                            drawablevoltage,
                            sharepercent,
                            shareamount,
                            receivedamount,
                            sharecertificatenos,
                            agreed,
                            price,
                            agreementperiod,
                            agreementterms,
                            ppa,
                            direct,
                            agent,
                            ownmachine,
                            thirdparty
                        )
                        VALUES (
                            @name,
                            @natureofbusiness,
                            @typeofconsumer,
                            @address,
                            @pan_number,     
                            @contactnumber,
                            @gstno,
                            @mail,
                            @htscno,
                            @edc,
                            @drawablevoltage,
                            @sharepercent,
                            @shareamount,
                            @receivedamount,
                            @sharecertificatenos,
                            @agreed,
                            @price,
                            @agreementperiod,
                            @agreementterms,
                            @ppa,
                            @direct,
                            @agent,
                            @ownmachine,
                            @thirdparty
                        );";
                    using (SqliteCommand cmd = new SqliteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", nam.Text);
                        cmd.Parameters.AddWithValue("@natureofbusiness", nob.Text);
                        cmd.Parameters.AddWithValue("@typeofconsumer", toc.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@address", address.Text);
                        cmd.Parameters.AddWithValue("@pan_number", pan.Text);
                        cmd.Parameters.AddWithValue("@contactnumber", contact.Text);
                        cmd.Parameters.AddWithValue("@gstno", gst.Text);
                        cmd.Parameters.AddWithValue("@mail", mail.Text);
                        cmd.Parameters.AddWithValue("@htscno", htsc.Text);
                        cmd.Parameters.AddWithValue("@edc", edc.Text);
                        cmd.Parameters.AddWithValue("@drawablevoltage", dv.SelectedItem?.ToString() ?? "");

                        string shareValue = sp.Text.Replace("%", "").Trim();

                        cmd.Parameters.AddWithValue("@sharepercent",
                            double.TryParse(shareValue, out var spv) ? spv : 0);

                        cmd.Parameters.AddWithValue("@shareamount", double.TryParse(sa.Text, out var sav) ? sav : 0);
                        cmd.Parameters.AddWithValue("@receivedamount", double.TryParse(ra.Text, out var rav) ? rav : 0);

                        cmd.Parameters.AddWithValue("@sharecertificatenos", scn.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@agreed", Agree.Text);

                        cmd.Parameters.AddWithValue("@price", double.TryParse(price.Text, out var pv) ? pv : 0);

                        cmd.Parameters.AddWithValue("@agreementperiod", ap.Text);
                        cmd.Parameters.AddWithValue("@agreementterms", at.Text);
                        cmd.Parameters.AddWithValue("@ppa", ppa.Text);

                        cmd.Parameters.AddWithValue("@direct", direct.IsChecked == true ? 1 : 0);
                        cmd.Parameters.AddWithValue("@agent", agent.IsChecked == true ? 1 : 0);
                        cmd.Parameters.AddWithValue("@ownmachine", om.IsChecked == true ? 1 : 0);
                        cmd.Parameters.AddWithValue("@thirdparty", tp.IsChecked == true ? 1 : 0);

                        cmd.ExecuteNonQuery();
                    }

                    con.Close();
                }

                ContentDialog dialog = new ContentDialog
                {
                    Title = "Success",
                    Content = "Consumer Details Saved Successfully",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                dialog.ShowAsync();
            }
            catch (Exception ex)
            {
                ContentDialog error = new ContentDialog
                {
                    Title = "Error",
                    Content = ex.Message,
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                error.ShowAsync();
            }

            ClearAllFields();
        }

        /// <summary>
        /// The reg_PointerEntered
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PointerRoutedEventArgs"/></param>
        private void reg_PointerEntered(object sender, PointerRoutedEventArgs e) => AnimateButton(1.10);

        /// <summary>
        /// The reg_PointerExited
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PointerRoutedEventArgs"/></param>
        private void reg_PointerExited(object sender, PointerRoutedEventArgs e) => AnimateButton(1.0);

        /// <summary>
        /// The sp_LostFocus
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="RoutedEventArgs"/></param>
        private void sp_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(sp.Text))
            {
                string value = sp.Text.Replace("%", "").Trim();

                if (double.TryParse(value, out double percent))
                {
                    sp.Text = percent + " %";
                }
            }
        }

        /// <summary>
        /// The TxtHTSCNo_BeforeTextChanging
        /// </summary>
        /// <param name="sender">The sender<see cref="TextBox"/></param>
        /// <param name="args">The args<see cref="TextBoxBeforeTextChangingEventArgs"/></param>
        private void TxtHTSCNo_BeforeTextChanging(TextBox sender, TextBoxBeforeTextChangingEventArgs args)
        {
            // Allow only digits
            if (!System.Text.RegularExpressions.Regex.IsMatch(args.NewText, @"^\d*$"))
            {
                args.Cancel = true;
                return;
            }

            // Limit to 12 digits
            if (args.NewText.Length > 12)
            {
                args.Cancel = true;
            }
        }

        #endregion
    }
}

