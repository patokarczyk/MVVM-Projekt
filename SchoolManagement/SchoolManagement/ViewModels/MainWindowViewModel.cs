using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.Helpers;
using SchoolManagement.Helpers.Messages;
using SchoolManagement.ViewModels.All;
using SchoolManagement.ViewModels.Business;
using SchoolManagement.ViewModels.Single;
using SchoolManagement.Views.Single;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Data;
using System.Windows.Input;

namespace SchoolManagement.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        #region TopAndSideMenuCommand

        //public ICommand OpenAddressView { get => new BaseCommand(() => CreateView(new AddressViewModel())); }

        public ICommand OpenLibraryBookUsageViewCommand { get; set; }
        public ICommand OpenAttendanceGradeAnalysisViewCommand { get; set; }
        public ICommand OpenStudentsViewCommand { get; set; }
        public ICommand OpenAddStudentViewCommand { get; set; }
        public ICommand OpenEventParticipantsViewCommand { get; set; }
        public ICommand OpenAddEventParticipantViewCommand { get; set; }
        public ICommand OpenClassesViewCommand { get; set; }
        public ICommand OpenAddClassViewCommand { get; set; }
        public ICommand OpenExamsViewCommand { get; set; }
        public ICommand OpenAddExamViewCommand { get; set; }
        public ICommand OpenGradesViewCommand { get; set; }
        public ICommand OpenAddGradeViewCommand { get; set; }
        public ICommand OpenLibraryBooksViewCommand { get; set; }
        public ICommand OpenAddLibraryBookViewCommand { get; set; }
        public ICommand OpenParentsViewCommand { get; set; }
        public ICommand OpenAddParentViewCommand { get; set; }
        public ICommand OpenSchoolEventsViewCommand { get; set; }
        public ICommand OpenAddSchoolEventViewCommand { get; set; }
        public ICommand OpenSubjectsViewCommand { get; set; }
        public ICommand OpenAddSubjectViewCommand { get; set; }
        public ICommand OpenTeachersViewCommand { get; set; }
        public ICommand OpenAddTeacherViewCommand { get; set; }
        #endregion

        public MainWindowViewModel()
        {
            //OpenAllCustomersViewCommand = new BaseCommand(() => CreateListView<CustomersViewModel>());
            //OpenNewCustomerViewCommand = new BaseCommand(() => CreateView(new CustomerViewModel()));
            OpenLibraryBookUsageViewCommand = new BaseCommand(() => OpenLibraryBookUsageView());

            OpenAttendanceGradeAnalysisViewCommand = new BaseCommand(() => OpenAttendanceGradeAnalysisView());

            OpenStudentsViewCommand = new BaseCommand(() => OpenStudentsView());
            OpenAddStudentViewCommand = new BaseCommand(() => OpenAddStudentView());

            OpenEventParticipantsViewCommand = new BaseCommand(() => OpenEventParticipantsView());
            OpenAddEventParticipantViewCommand = new BaseCommand(() => OpenAddEventParticipantView());

            OpenClassesViewCommand = new BaseCommand(() => OpenClassesView());
            OpenAddClassViewCommand = new BaseCommand(() => OpenAddClassView());

            OpenExamsViewCommand = new BaseCommand(() => OpenExamsView());
            OpenAddExamViewCommand = new BaseCommand(() => OpenAddExamView());

            OpenGradesViewCommand = new BaseCommand(() => OpenGradesView());
            OpenAddGradeViewCommand = new BaseCommand(() => OpenAddGradeView());

            OpenLibraryBooksViewCommand = new BaseCommand(() => OpenLibraryBooksView());
            OpenAddLibraryBookViewCommand = new BaseCommand(() => OpenAddLibraryBookView());

            OpenParentsViewCommand = new BaseCommand(() => OpenParentsView());
            OpenAddParentViewCommand = new BaseCommand(() => OpenAddParentView());

            OpenSchoolEventsViewCommand = new BaseCommand(() => OpenSchoolEventsView());
            OpenAddSchoolEventViewCommand = new BaseCommand(() => OpenAddSchoolEventView());

            OpenSubjectsViewCommand = new BaseCommand(() => OpenSubjectsView());
            OpenAddSubjectViewCommand = new BaseCommand(() => OpenAddSubjectView());

            OpenTeachersViewCommand = new BaseCommand(() => OpenTeachersView());
            OpenAddTeacherViewCommand = new BaseCommand(() => OpenAddTeacherView());



            Student = new(CreateStudent());
            Workspaces = new();
            Workspaces.CollectionChanged += OnWorkspacesChanged;
            WeakReferenceMessenger.Default.Register<OpenViewMessage>(this, (sender, message) => 
            {
                CreateView(message.WorkspaceToBeOpened);
            });
        }

        #region Buttons in side bar

        public ReadOnlyCollection<CommandViewModel> Student { get; set; }

        private List<CommandViewModel> CreateStudent()
        {
            return new()
            {
                new CommandViewModel("Library Book Usage", OpenLibraryBookUsageViewCommand),

                new CommandViewModel("Attendance Grade Analysis", OpenAttendanceGradeAnalysisViewCommand),

                new CommandViewModel("Students", OpenStudentsViewCommand),
                new CommandViewModel("Add Student", OpenAddStudentViewCommand),

                new CommandViewModel("Event Participants", OpenEventParticipantsViewCommand),
                new CommandViewModel("Add Event Participant", OpenAddEventParticipantViewCommand),

                new CommandViewModel("Classes", OpenClassesViewCommand),
                new CommandViewModel("Add Class", OpenAddClassViewCommand),

                new CommandViewModel("Exams", OpenExamsViewCommand),
                new CommandViewModel("Add Exam", OpenAddExamViewCommand),

                new CommandViewModel("Grades", OpenGradesViewCommand),
                new CommandViewModel("Add Grade", OpenAddGradeViewCommand),

                new CommandViewModel("Library Books", OpenLibraryBooksViewCommand),
                new CommandViewModel("Add Library Book", OpenAddLibraryBookViewCommand),

                new CommandViewModel("Parents", OpenParentsViewCommand),
                new CommandViewModel("Add Parent", OpenAddParentViewCommand),

                new CommandViewModel("School Events", OpenSchoolEventsViewCommand),
                new CommandViewModel("Add School Event", OpenAddSchoolEventViewCommand),

                new CommandViewModel("Subjects", OpenSubjectsViewCommand),
                new CommandViewModel("Add Subject", OpenAddSubjectViewCommand),

                new CommandViewModel("Teachers", OpenTeachersViewCommand),
                new CommandViewModel("Add Teacher", OpenAddTeacherViewCommand),
                //new CommandViewModel("New customer", OpenNewCustomerViewCommand)
            };
        }

        private void OpenLibraryBookUsageView()
        {
            CreateListView<LibraryBookUsageViewModel>();
        }

        private void OpenAttendanceGradeAnalysisView()
        {
            CreateListView<AttendanceGradeAnalysisViewModel>();
        }

        private void OpenStudentsView()
        {
            CreateListView<StudentsViewModel>();
        }

        private void OpenAddStudentView()
        {
            StudentAddViewModel StudentAddView = new StudentAddViewModel();
            CreateView(StudentAddView);
        }
        private void OpenEventParticipantsView()
        {
            CreateListView<EventParticipantsViewModel>();
        }

        private void OpenAddEventParticipantView()
        {
            EventParticipantAddViewModel EventParticipantAddView = new EventParticipantAddViewModel();
            CreateView(EventParticipantAddView);
        }
        private void OpenClassesView()
        {
            CreateListView<ClassesViewModel>();
        }

        private void OpenAddClassView()
        {
            ClassAddViewModel ClassAddView = new ClassAddViewModel();
            CreateView(ClassAddView);
        }
        private void OpenExamsView()
        {
            CreateListView<ExamsViewModel>();
        }

        private void OpenAddExamView()
        {
            ExamAddViewModel ExamAddView = new ExamAddViewModel();
            CreateView(ExamAddView);
        }
        private void OpenGradesView()
        {
            CreateListView<GradesViewModel>();
        }

        private void OpenAddGradeView()
        {
            GradeAddViewModel GradeAddView = new GradeAddViewModel();
            CreateView(GradeAddView);
        }
        private void OpenLibraryBooksView()
        {
            CreateListView<LibraryBooksViewModel>();
        }

        private void OpenAddLibraryBookView()
        {
            LibraryBookAddViewModel LibraryBookAddView = new LibraryBookAddViewModel();
            CreateView(LibraryBookAddView);
        }
        private void OpenParentsView()
        {
            CreateListView<ParentsViewModel>();
        }

        private void OpenAddParentView()
        {
            ParentAddViewModel ParentAddView = new ParentAddViewModel();
            CreateView(ParentAddView);
        }
        private void OpenSchoolEventsView()
        {
            CreateListView<SchoolEventsViewModel>();
        }

        private void OpenAddSchoolEventView()
        {
            SchoolEventAddViewModel SchoolEventAddView = new SchoolEventAddViewModel();
            CreateView(SchoolEventAddView);
        }
        private void OpenSubjectsView()
        {
            CreateListView<SubjectsViewModel>();
        }

        private void OpenAddSubjectView()
        {
            SubjectAddViewModel SubjectAddView = new SubjectAddViewModel();
            CreateView(SubjectAddView);
        }
        private void OpenTeachersView()
        {
            CreateListView<TeachersViewModel>();
        }

        private void OpenAddTeacherView()
        {
            TeacherAddViewModel TeacherAddView = new TeacherAddViewModel();
            CreateView(TeacherAddView);
        }
        #endregion

        #region Tabs

        public ObservableCollection<WorkspaceViewModel> Workspaces { get; set; }
        private void OnWorkspacesChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null && e.NewItems.Count != 0)
                foreach (WorkspaceViewModel workspace in e.NewItems)
                    workspace.RequestClose += onWorkspaceRequestClose;

            if (e.OldItems != null && e.OldItems.Count != 0)
                foreach (WorkspaceViewModel workspace in e.OldItems)
                    workspace.RequestClose -= onWorkspaceRequestClose;
        }

        private void onWorkspaceRequestClose(object sender, EventArgs e)
        {
            WorkspaceViewModel? workspace = sender as WorkspaceViewModel;
            if (workspace != null)
            {
                Workspaces.Remove(workspace);
            }
        }

        #endregion

        #region Helepers

        private void CreateView(WorkspaceViewModel workspace)
        {
            Workspaces.Add(workspace);
            SetActiveWorkspace(workspace);
        }

        private void CreateListView<WorkspaceViewModelType>() where WorkspaceViewModelType : WorkspaceViewModel, new()
        {
            WorkspaceViewModel? workspace = Workspaces.FirstOrDefault(vm => vm is WorkspaceViewModelType);
            if (workspace == null)
            {
                workspace = new WorkspaceViewModelType();
                Workspaces.Add(workspace);
            }
            SetActiveWorkspace(workspace);
        }

        private void SetActiveWorkspace(WorkspaceViewModel workspace)
        {
            Debug.Assert(Workspaces.Contains(workspace));

            ICollectionView collectionView = CollectionViewSource.GetDefaultView(Workspaces);
            if (collectionView != null)
                collectionView.MoveCurrentTo(workspace);
        }

        #endregion
    }
}
