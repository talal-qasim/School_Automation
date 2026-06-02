# User Interface & Code Patterns

Real-world code examples extracted directly from the School Automation codebase to ensure strict structural and visual styling compliance for new features.

---

## 🎴 1. Card Component Pattern
WPF cards are built using a nested `Border` layout to produce rounded card grids with drop shadows or specific border boundaries.
*(Source: `LandingPage.xaml` lines 9-12)*
```xml
<Border Background="#F0EFF8" Padding="20">
    <Border Background="White" CornerRadius="10"
            BorderBrush="#E0DEEB" BorderThickness="1">
        <StackPanel>
            <!-- Content goes here -->
        </StackPanel>
    </Border>
</Border>
```

---

## 🖱️ 2. Accent Button Pattern
Buttons are enclosed inside a stylized `Border` to control border radius, border brushes, and alignment parameters.
*(Source: `LandingPage.xaml` lines 56-74)*
```xml
<Border Background="#F7F6FF" CornerRadius="8"
        BorderBrush="#D6D3F5" BorderThickness="1"
        Margin="0,0,0,16" Cursor="Hand">
    <Button x:Name="btnTeacher"
            Background="Transparent" BorderThickness="0"
            Height="70" Click="btnTeacher_Click">
        <StackPanel Orientation="Horizontal" HorizontalAlignment="Left" Margin="16,0">
            <TextBlock Text="👨‍🏫" FontSize="28" VerticalAlignment="Center"/>
            <StackPanel Margin="16,0,0,0" VerticalAlignment="Center">
                <TextBlock Text="Register as Teacher"
                           FontSize="15" FontWeight="SemiBold"
                           Foreground="#3C3489"/>
                <TextBlock Text="Submit your details for school enrollment"
                           FontSize="11" Foreground="#888"
                           Margin="0,3,0,0"/>
            </StackPanel>
        </StackPanel>
    </Button>
</Border>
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
