---
trigger: always_on
description: Rules for visual styles, XAML design tokens, layouts, fonts, forms, and custom PDFsharp design patterns.
---

# UI Design System & Styling Rules

These rules define the design tokens, fonts, XAML layout structures, and visual controls to maintain a premium look and feel across the School Automation application.

---

## 🎨 Design Tokens & Brushes
The application styling utilizes a cohesive, highly accessible purple/lavender color scheme:

| Visual Element | Hex Color | Description |
| :--- | :--- | :--- |
| **Primary Purple** | `#3C3489` | Base brand color for Headers, Dark Buttons, and branding panels. |
| **Background Lavender** | `#F0EFF8` | Light layout wrapper background. |
| **Border Purple/Gray** | `#E0DEEB` | Light outline for grids, lists, and forms. |
| **Inner Card Fill** | `White` | Base grid cards and container panels. |
| **Soft Lilac Text/FG** | `#EEEDFE` | Light contrast headings inside primary headers. |
| **Subtitle Gray-Lilac** | `#AFA9EC` | Standard secondary labels. |
| **Light Button Background**| `#F7F6FF` | Student/Teacher navigation button fill. |
| **Light Button Border** | `#D6D3F5` | Outline color for default buttons. |

---

## ✍️ Typography & Fonts
- **WPF Native Controls**: Default System Font (Segoe UI) or Times New Roman.
- **PDF Generation Fonts**: Uses Times New Roman as standard, dynamically resolved via `SimpleFontResolver`:
  - Main Title: `TimesNewRoman, 18pt, Bold`
  - Subtitle / Spell Title: `TimesNewRoman, 13pt, Bold`
  - Table Header: `TimesNewRoman, 12pt, Bold`
  - Table Cell Text: `TimesNewRoman, 11pt, Regular`
  - Notes Section: `TimesNewRoman, 11pt, Italic`

---

## 🔳 Spacing, Padding, and Borders
- **Card Corner Radius**: Cards and panels must maintain a smooth visual outline:
  - Container Border Corner Radius: `10`
  - Buttons Corner Radius: `8`
- **Standard Paddings/Margins**:
  - Border Padding: `20`
  - Title/Header Padding: `24,28`
  - Section Margins: `40,40,40,0`
  - Element Margin Separation: `0,0,0,16`

---

## 📝 UI Component Layout Patterns

### 1. Button Patterns (Copied from LandingPage.xaml)
```xml
<!-- Light Accent Button -->
<Border Background="#F7F6FF" CornerRadius="8"
        BorderBrush="#D6D3F5" BorderThickness="1"
        Margin="0,0,0,16" Cursor="Hand">
    <Button x:Name="btnStudent"
            Background="Transparent" BorderThickness="0"
            Height="70" Click="btnStudent_Click">
        <StackPanel Orientation="Horizontal" HorizontalAlignment="Left" Margin="16,0">
            <TextBlock Text="🎓" FontSize="28" VerticalAlignment="Center"/>
            <StackPanel Margin="16,0,0,0" VerticalAlignment="Center">
                <TextBlock Text="Register as Student"
                           FontSize="15" FontWeight="SemiBold"
                           Foreground="#3C3489"/>
                <TextBlock Text="Fill in your details to apply for admission"
                           FontSize="11" Foreground="#888"
                           Margin="0,3,0,0"/>
            </StackPanel>
        </StackPanel>
    </Button>
</Border>
```

### 2. Form Inputs & Registration Grid
```xml
<Grid Margin="10">
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="Auto" MinWidth="130"/>
        <ColumnDefinition Width="*"/>
    </Grid.ColumnDefinitions>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto" MinHeight="36"/>
        <RowDefinition Height="Auto" MinHeight="36"/>
    </Grid.RowDefinitions>

    <!-- Row 1: Full Name -->
    <Label Content="Full Name: *" Grid.Row="0" Grid.Column="0" VerticalAlignment="Center" FontWeight="SemiBold" Foreground="#3C3489"/>
    <TextBox x:Name="txtFullName" Grid.Row="0" Grid.Column="1" Height="26" VerticalAlignment="Center"/>
</Grid>
```

### 3. Modal / Dialog Pattern
Always use structured validation checks before popping dialog messages:
```csharp
MessageBox.Show("Teacher has been successfully registered!", "Registration Successful", MessageBoxButton.OK, MessageBoxImage.Information);
```

---

## 🚫 Forbidden Visual & Style Choices
- **NO Default Grids/Borders**: Avoid using raw un-styled WPF default grids; always configure a background brush and border thickness.
- **NO Blinding Colors**: Do not use raw primary green/red colors for user interface elements; always use HSL tailored tones and integrated branding colors.
- **NO Direct Layout Hardcoding**: Avoid setting absolute positional alignments where standard `StackPanel` or dynamic `Grid` row/column definitions are more resilient to screen size changes.
