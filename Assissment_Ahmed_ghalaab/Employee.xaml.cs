using Assissment_Ahmed_ghalaab.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Assissment_Ahmed_ghalaab
{
    /// <summary>
    /// Interaction logic for Employee.xaml
    /// </summary>
    public partial class Employee : Window
    {
        public Connectionstring context = new Connectionstring();
        public Employee(int employeeId)
        {
            InitializeComponent();
            LoadRequasts();
            var user = context.Users.FirstOrDefault(u => u.UserID == employeeId);
            LoadEpmloyees(user); 
        }
        
        public void LoadRequasts()
        {
            DgShow.ItemsSource = context.LeaveRequest.ToList();
        }
        public void LoadEpmloyees(User user)
        {
            DgInformation.Items.Add(user);
        }

        private void DgShow_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgShow.SelectedItem is LeaveRequest leave)
            {
                txtStartDate.Text = leave.StartDate.ToString();
                CmLeavetype.Text = leave.LeaveType.ToString();
                CmRequst.Text = "Pending";
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (DgShow.SelectedItem is User user)
            {
                user.UserPhone = txtPhone.Text;
                context.Update(user);
            }
            context.SaveChanges();
            LoadRequasts();
        }

        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            if (DgShow.SelectedItem is LeaveRequest leave)
            {
                leave.StartDate = DateOnly.Parse(txtStartDate.Text);
                leave.RequestStatus = CmRequst.Text;
                CmLeavetype.Text = "Pending";
                context.LeaveRequest.Add(leave);
            }
            context.SaveChanges();
            LoadRequasts();
        }

        private void DgInformation_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgInformation.SelectedItem is User user)
            {
                txtPhone.Text = user.UserPhone;
            }
        }
    }
}
