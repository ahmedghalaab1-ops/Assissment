using Assissment_Ahmed_ghalaab.Models;
using Microsoft.EntityFrameworkCore;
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
using System.Xml.Serialization;

namespace Assissment_Ahmed_ghalaab
{
    /// <summary>
    /// Interaction logic for Manager.xaml
    /// </summary>
    public partial class Manager : Window
    {
        public Connectionstring context =  new Connectionstring();
        public Manager()
        {
            InitializeComponent();
            LoadEpmloyees();
            LoadLeaveRequast();
        }
        public void LoadEpmloyees()
        {
            DgEmployees.ItemsSource = context.Users.ToList();
        }
        public void LoadLeaveRequast()
        {
            DgRequsts.ItemsSource = context.LeaveRequest.ToList();
        }
        public void Clear()
        {
            txtEmployeeJobtitle.Text = string.Empty;
            txtEmployeename.Text = string.Empty;
            txtEmployeePhone.Text = string.Empty;
            txtEmployeeSalary.Text = string.Empty;
        }

        private void DgEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgEmployees.SelectedItem is User user)
            {
                txtEmployeename.Text = user.UserName;
                txtEmployeePhone.Text = user.UserPhone;
                txtEmployeeSalary.Text = user.Salary.ToString();
                txtEmployeeJobtitle.Text = user.JobTitle;
                txtDepartmentID.Text = user.DepartmentID.ToString();
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            User user = new User();
            user.UserName = txtEmployeename.Text;
            user.Salary = decimal.Parse(txtEmployeeSalary.Text);
            user.UserPhone = txtEmployeePhone.Text;
            user.JobTitle = txtEmployeeJobtitle.Text;
            user.DepartmentID = int.Parse(txtDepartmentID.Text);
            context.Users.Add(user);
            context.SaveChanges();
            LoadEpmloyees();
            Clear();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgEmployees.SelectedItem is User user)
            {
                user.UserName = txtEmployeename.Text;
                user.Salary = decimal.Parse(txtEmployeeSalary.Text);
                user.UserPhone = txtEmployeePhone.Text;
                user.JobTitle = txtEmployeeJobtitle.Text;
                context.Users.Update(user);
            }
            context.SaveChanges();
            LoadEpmloyees();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgEmployees.SelectedItem is User user)
            {
                context.Users.Remove(user);
            }
            context.SaveChanges();
            LoadEpmloyees();
        }

        private void DgRequsts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgRequsts.SelectedItem is LeaveRequest leave)
            {
                cmrequasts.Text = leave.RequestStatus;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (DgRequsts.SelectedItem is LeaveRequest leave)
            {
                leave.RequestStatus = cmrequasts.Text;
                context.LeaveRequest.Update(leave);
                context.SaveChanges();
                LoadLeaveRequast();
            }
        }

       
    }
}
