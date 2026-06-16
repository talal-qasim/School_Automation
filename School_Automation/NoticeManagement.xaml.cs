using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class NoticeManagement : Window
    {
        private readonly ObservableCollection<NoticeRow> _rows = new();

        public NoticeManagement()
        {
            InitializeComponent();
            dgNotices.ItemsSource = _rows;
            DatabaseHelper.FillClasses(cmbClass);
            LoadNotices();
        }

        private void cmbTarget_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            string target = ((ComboBoxItem)cmbTarget.SelectedItem).Content.ToString()!;
            cmbClass.IsEnabled = target is "Class" or "Section";
            cmbSection.IsEnabled = target == "Section";
            if (target == "All") { cmbClass.SelectedIndex = -1; cmbSection.ItemsSource = null; }
        }

        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cmbSection.ItemsSource = null;
            if (cmbClass.SelectedValue == null) return;
            int classId = Convert.ToInt32(cmbClass.SelectedValue);
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT SectionID, SectionName FROM dbo.SectionTable
                    WHERE ClassID = @CID AND IsActive = 1 ORDER BY SectionName", con);
                da.SelectCommand!.Parameters.AddWithValue("@CID", classId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbSection.ItemsSource = dt.DefaultView;
                cmbSection.DisplayMemberPath = "SectionName";
                cmbSection.SelectedValuePath = "SectionID";
            }
            catch { }
        }

        private void LoadNotices()
        {
            _rows.Clear();
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT n.NoticeID, n.Title, n.IsActive, n.PostedOn, n.NoticeType,
                           c.ClassName, sec.SectionName
                    FROM dbo.NoticeBoardTable n
                    LEFT JOIN dbo.ClassTable c ON n.ClassID = c.ClassID
                    LEFT JOIN dbo.SectionTable sec ON n.SectionID = sec.SectionID
                    ORDER BY n.PostedOn DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    string type = row["NoticeType"]?.ToString() ?? "All";
                    string label = type switch
                    {
                        "Class" => "Class: " + row["ClassName"],
                        "Section" => "Section: " + row["ClassName"] + " - " + row["SectionName"],
                        _ => "All"
                    };
                    _rows.Add(new NoticeRow
                    {
                        NoticeID = Convert.ToInt32(row["NoticeID"]),
                        Title = row["Title"].ToString()!,
                        TargetLabel = label,
                        PostedOn = row["PostedOn"] != DBNull.Value
                            ? Convert.ToDateTime(row["PostedOn"]).ToString("dd-MMM-yyyy HH:mm") : "",
                        IsActive = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"])
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading notices: " + ex.Message);
            }
        }

        private void btnPost_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Enter title and content.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string target = ((ComboBoxItem)cmbTarget.SelectedItem).Content.ToString()!;
            int? classId = null, sectionId = null;
            if (target == "Class")
            {
                if (cmbClass.SelectedValue == null) { MessageBox.Show("Select a class."); return; }
                classId = Convert.ToInt32(cmbClass.SelectedValue);
            }
            else if (target == "Section")
            {
                if (cmbSection.SelectedValue == null) { MessageBox.Show("Select a section."); return; }
                sectionId = Convert.ToInt32(cmbSection.SelectedValue);
                classId = Convert.ToInt32(cmbClass.SelectedValue);
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO dbo.NoticeBoardTable
                        (Title, Content, PostedOn, IsActive, NoticeType, ClassID, SectionID, PostedByID)
                    VALUES
                        (@Title, @Content, GETDATE(), 1, @Type, @ClassID, @SectionID, @AdminID)", con);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@Content", txtContent.Text.Trim());
                cmd.Parameters.AddWithValue("@Type", target);
                cmd.Parameters.AddWithValue("@ClassID", (object?)classId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SectionID", (object?)sectionId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AdminID", DatabaseHelper.GetAdminUserId());
                cmd.ExecuteNonQuery();

                txtTitle.Clear();
                txtContent.Clear();
                LoadNotices();
                MessageBox.Show("Notice posted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            if (dgNotices.SelectedItem is not NoticeRow row) return;
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                new SqlCommand("UPDATE dbo.NoticeBoardTable SET IsActive = 0 WHERE NoticeID = @ID", con)
                { Parameters = { new SqlParameter("@ID", row.NoticeID) } }.ExecuteNonQuery();
                LoadNotices();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();

        public class NoticeRow
        {
            public int NoticeID { get; set; }
            public string Title { get; set; } = "";
            public string TargetLabel { get; set; } = "";
            public string PostedOn { get; set; } = "";
            public bool IsActive { get; set; }
        }
    }
}
