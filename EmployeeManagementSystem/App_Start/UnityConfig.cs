using System.Web.Mvc;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.DataAccess;
using Unity;
using Unity.WebApi;

namespace EmployeeManagementSystem.App_Start
{ 
        public static class UnityConfig
        {
            public static void RegisterComponents()
            {
                var container = new UnityContainer();

                // Register your interfaces and implementations
                container.RegisterType<IEmployee, DAEmployee>();
                container.RegisterType<IDepartment, DADepartment>();
                container.RegisterType<IDesignation, DADesignation>();
                container.RegisterType<IDivision, DADivision>();
                container.RegisterType<IEducation, DAEducation>();
                container.RegisterType<IHometown, DAHometown>();
                container.RegisterType<ILocation, DALocation>();


                // Set the dependency resolver for MVC
                DependencyResolver.SetResolver(new UnityDependencyResolver(container));
            }
    }
}