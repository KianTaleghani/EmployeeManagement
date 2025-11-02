namespace Client.ApplicationState
{
    public class AllState
    {
        public Action? Action { get; set; }
        public bool ShowGeneralDepartment { get; set; }
        
        public void GeneralDepartmentClicked()
        {
            ResetAll();
            ShowGeneralDepartment = true;
            Action?.Invoke();
        }

        public bool ShowDepartment { get; set; }
        public void DepartmentClicked()
        {
            ResetAll();
            ShowDepartment = true;
            Action?.Invoke();
        }


        public bool ShowBranch { get; set; }
        public void BranchClicked()
        {
            ResetAll();
            ShowBranch = true;
            Action?.Invoke();
        }


        public bool ShowCountry{ get; set; }
        public void CountryClicked()
        {
            ResetAll();
            ShowCountry = true;
            Action?.Invoke();
        }


        public bool ShowCity { get; set; }
        public void CityClicked()
        {
            ResetAll();
            ShowCity = true;
            Action?.Invoke();
        }


        public bool ShowTown { get; set; }
        public void TownClicked()
        {
            ResetAll();
            ShowTown = true;
            Action?.Invoke();
        }


        public bool ShowUser{ get; set; }
        public void UserClicked()
        {
            ResetAll();
            ShowUser = true;
            Action?.Invoke();
        }

        public bool ShowEmployee { get; set; } = true;
        public void EmployeeClicked()
        {
            ResetAll();
            ShowEmployee = true;
            Action?.Invoke();
        }

        public bool ShowOvertimeType { get; set; }
        public void OvertimeTypeClicked()
        {
            ResetAll();
            ShowOvertimeType = true;
            Action?.Invoke();
        }


        public bool ShowOvertime { get; set; }
        public void OvertimeClicked()
        {
            ResetAll();
            ShowOvertime = true;
            Action?.Invoke();
        }


        public bool ShowSanctionType { get; set; }
        public void SanctionTypeClicked()
        {
            ResetAll();
            ShowSanctionType = true;
            Action?.Invoke();
        }

        public bool ShowSanction { get; set; }
        public void SanctionClicked()
        {
            ResetAll();
            ShowSanction = true;
            Action?.Invoke();
        }


        public bool ShowVacationType { get; set; }
        public void VacationTypeClicked()
        {
            ResetAll();
            ShowVacationType = true;
            Action?.Invoke();
        }

        public bool ShowVacation { get; set; }
        public void VacationClicked()
        {
            ResetAll();
            ShowVacation = true;
            Action?.Invoke();
        }


        public bool ShowHealth { get; set; }
        public void HealthClicked()
        {
            ResetAll();
            ShowHealth = true;
            Action?.Invoke();
        }


        private void ResetAll()
        {
            ShowGeneralDepartment = false;
            ShowDepartment = false;
            ShowBranch = false;

            ShowCountry = false;
            ShowCity = false;
            ShowTown=false;

            ShowUser=false;
            ShowEmployee=false;

            ShowVacation=false;
            ShowVacationType=false;

            ShowHealth=false;

            ShowSanction=false;
            ShowSanctionType=false;

            ShowOvertime=false;
            ShowOvertimeType=false;
        }
    }
}
