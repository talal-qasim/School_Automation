# User Interface & Code Patterns

Real-world code examples extracted directly from the School Automation codebase to ensure strict structural and visual styling compliance for new features.

---

## 🎴 1. Card Component Pattern
WPF cards are built using `materialDesign:Card` to produce rounded card grids with native Material Design drop shadows and elevations.
*(Source: `LandingPage.xaml`)*
```xml
<materialDesign:Card Margin="30,50,30,30" UniformCornerRadius="12" materialDesign:ElevationAssist.Elevation="Dp3">
    <StackPanel>
        <!-- Content goes here -->
    </StackPanel>
</materialDesign:Card>
```

---

## 🖱️ 2. Accent Button Pattern
Buttons are styled using `MaterialDesignOutlinedButton` or `MaterialDesignRaisedButton` with integrated ripple effects, rounded corners, and PackIcons.
*(Source: `LandingPage.xaml`)*
```xml
<Button x:Name="btnTeacher" Style="{StaticResource MaterialDesignOutlinedButton}" Height="64" Margin="0,0,0,16" Click="btnTeacher_Click" materialDesign:ButtonAssist.CornerRadius="8">
    <StackPanel Orientation="Horizontal" HorizontalAlignment="Left" Width="280">
        <materialDesign:PackIcon Kind="Teach" Width="30" Height="30" VerticalAlignment="Center" Margin="10,0,20,0"/>
        <StackPanel VerticalAlignment="Center">
            <TextBlock Text="Login as Teacher" FontSize="15" FontWeight="SemiBold"/>
            <TextBlock Text="Manage attendance and results" FontSize="11" Opacity="0.7"/>
        </StackPanel>
    </StackPanel>
</Button>
```

---

## 📋 3. Form Layout & Field Validations
Forms utilize a validation method check followed by parameterized SQL writing blocks in the code-behind page.
*(Source: `TeacherForm.xaml.cs` lines 19-49)*
```csharp
private bool ValidateFields()
{
    if (string.IsNullOrWhiteSpace(txtFullName.Text))
    { MessageBox.Show("Please enter Full Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

    if (string.IsNullOrWhiteSpace(txtFatherName.Text))
    { MessageBox.Show("Please enter Father Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

    if (dpDOB.SelectedDate == null)
    { MessageBox.Show("Please select Date of Birth.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

    if (cmbGender.SelectedItem == null)
    { MessageBox.Show("Please select Gender.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

    return true;
}
```

---

## 🔄 4. Direct Database Loading Pattern
Loading relational parameters from SQL tables and binding them directly to control indices.
*(Source: `MainWindow.xaml.cs` lines 21-44)*
```csharp
private void LoadClasses()
{
    try
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            con.Open();
            string query = "SELECT ClassID, ClassName FROM dbo.ClassTable ORDER BY ClassID";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbClass.ItemsSource = dt.DefaultView;
            cmbClass.DisplayMemberPath = "ClassName";
            cmbClass.SelectedValuePath = "ClassID";
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error loading classes:\n{ex.Message}",
            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
```

---

## 📄 5. Custom PDFsharp watermarking Pattern
Dynamic in-memory opacity scaling of image assets and PDF page drawing.
*(Source: `ExamSchedulePdfGenerator.xaml.cs` lines 288-315)*
```csharp
private static XImage LoadFadedLogo(string logoPath, double opacity)
{
    BitmapImage original = new BitmapImage();
    original.BeginInit();
    original.CacheOption = BitmapCacheOption.OnLoad;
    original.UriSource = new Uri(logoPath, UriKind.Absolute);
    original.EndInit();

    DrawingVisual drawingVisual = new DrawingVisual();
    using (DrawingContext drawingContext = drawingVisual.RenderOpen())
    {
        drawingContext.PushOpacity(opacity);
        drawingContext.DrawImage(original, new Rect(0, 0, original.PixelWidth, original.PixelHeight));
        drawingContext.Pop();
    }

    RenderTargetBitmap bmp = new RenderTargetBitmap(
        original.PixelWidth, original.PixelHeight, 96, 96, PixelFormats.Pbgra32);
    bmp.Render(drawingVisual);

    MemoryStream ms = new MemoryStream();
    PngBitmapEncoder encoder = new PngBitmapEncoder();
    encoder.Frames.Add(BitmapFrame.Create(bmp));
    encoder.Save(ms);
    ms.Position = 0;

    return XImage.FromStream(ms);
}
```
