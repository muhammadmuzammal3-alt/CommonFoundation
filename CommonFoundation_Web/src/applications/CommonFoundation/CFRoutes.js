import React from "react";
import AuditPage from "./Views/Audit/AuditPage";
import UsersPage from "./Views/Users/UsersPage";
import RolesPage from "./Views/Roles/RolesPage";
import VendorsPage from "./Views/Vendors/VendorsPage";
import MachinesPage from "./Views/Machines/MachinesPage";
import Dashboard from "../../container/Dashboards/index";
import UserTypesPage from "./Views/UserTypes/UserTypesPage";
import LocationsPage from "./Views/Locations/LocationsPage";
import UserGroupsPage from "./Views/UserGroups/UserGroupsPage";
import PreferencePage from "./Views/Preferences/PreferencePage";
import PeripheralsPage from "./Views/Peripherals/PeripheralsPage";
import ServiceGroupsPage from "./Views/ServiceGroups/ServiceGroupsPage";
import MachineModelsPage from "./Views/MachineModels/MachineModelsPage";
import ServicePointsPage from "./Views/ServicePoints/ServicePointsPage";
import OrganizationsPage from "./Views/Organizations/OrganizationsPage";
import HolidayProfilesPage from "./Views/HolidayProfiles/HolidayProfilesPage";
import MachineFamiliesPage from "./Views/MachineFamilies/MachineFamiliesPage";
import WorkingSchedulesPage from "./Views/WorkingShedules/WorkingSchedulesPage";
import PeripheralsTypesPage from "./Views/PeripheralsTypes/PeripheralsTypesPage";
import OrganizationTypesPage from "./Views/OrganizationTypes/OrganizationTypesPage";
import MachineConfigurationsPage from "./Views/MachineConfigurations/MachineConfiguartionsPage";
import TranslationPage from "./Views/Translation/TranslationPage";
import ContactsPage from "./Views/Contacts/ContactsPage";
import DevexpressReportViewer from "../../shared/components/DevexpressReportViewer/DevexpressReportViewer";
import { routesExtensions } from "../../constants";
import { SCREENS_IDS } from "../../system/global-enums";

const CommonFoundationRoutes = [
  {
    route: `/dashboard`,
    name: "dashboard",
    title: "dashboard",
    icon: <i className="fas fa-home" />,
    component: Dashboard,
    screenId: 1,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Users`,
    name: "users",
    title: "users",
    icon: <i className="fas fa-user" />,
    component: UsersPage,
    screenId: SCREENS_IDS.USERS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Roles`,
    name: "role",
    title: "roles",
    icon: <i className="fas fa-book" />,
    component: RolesPage,
    screenId: SCREENS_IDS.ROLES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/UserGroups`,
    name: "user_groups",
    title: "user_groups",
    icon: <i className="fas fa-users" />,
    component: UserGroupsPage,
    screenId: SCREENS_IDS.USER_GROUPS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Organizations`,
    name: "organizations",
    title: "organizations",
    icon: <i className="fas fa-building" />,
    component: OrganizationsPage,
    screenId: SCREENS_IDS.ORGANIZATIONS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Contacts`,
    name: "contacts",
    title: "contacts",
    icon: <i className="fas fa-building" />,
    component: ContactsPage,
    screenId: SCREENS_IDS.CONTACTS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Vendors`,
    name: "vendors",
    title: "vendors",
    icon: <i className="fas fa-cog" />,
    component: VendorsPage,
    screenId: SCREENS_IDS.VENDORS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Peripherals`,
    name: "peripherals",
    title: "peripherals",
    icon: <i className="fab fa-pinterest-square" />,
    component: PeripheralsPage,
    screenId: SCREENS_IDS.PERIPHERALS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/PeripheralTypes`,
    name: "peripherals_types",
    title: "peripherals_types",
    icon: <i className="fab fa-pinterest-square" />,
    component: PeripheralsTypesPage,
    screenId: SCREENS_IDS.PERIPHERALS_TYPES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/MachineFamilies`,
    name: "machine_families",
    title: "machine_families",
    icon: <i className="fas fa-cog" />,
    component: MachineFamiliesPage,
    screenId: SCREENS_IDS.MACHINE_FAMILES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/MachineModels`,
    name: "machine_models",
    title: "machine_models",
    icon: <i className="fas fa-cog" />,
    component: MachineModelsPage,
    screenId: SCREENS_IDS.MACHINE_FAMILES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Machines`,
    name: "machines",
    title: "machines",
    icon: <i className="fas fa-cog" />,
    component: MachinesPage,
    screenId: SCREENS_IDS.MACHINES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/HolidayProfiles`,
    name: "holiday_profiles",
    title: "holiday_profiles",
    icon: <i className="fas fa-gift" />,
    component: HolidayProfilesPage,
    screenId: SCREENS_IDS.HOLIDAY_PROFILES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/WorkingSchedules`,
    name: "working_schedules",
    title: "working_schedules",
    icon: <i className="fas fa-clock" />,
    component: WorkingSchedulesPage,
    screenId: SCREENS_IDS.WORKING_SCHEDULES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/OrganizationTypes`,
    name: "organization_types",
    title: "organization_types",
    icon: <i className="fas fa-building" />,
    component: OrganizationTypesPage,
    screenId: SCREENS_IDS.ORGANIZATION_TYPES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/UserTypes`,
    name: "user_types",
    title: "user_types",
    icon: <i className="fas fa-user" />,
    component: UserTypesPage,
    screenId: SCREENS_IDS.USER_TYPES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Audits`,
    name: "audit",
    title: "audit",
    icon: <i className="fas fa-book" />,
    component: AuditPage,
    screenId: SCREENS_IDS.AUDIT_SCREEN_ID,
  },

  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/MachineConfigurations`,
    name: "machine_configuration",
    title: "machine_configuration",
    icon: <i className="fas fa-cog" />,
    component: MachineConfigurationsPage,
    screenId: SCREENS_IDS.MACHINE_CONFIGURATION_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/ServiceGroups`,
    name: "service_point_groups",
    title: "service_groups",
    icon: <i class="fas fa-map-marker-alt" />,
    component: ServiceGroupsPage,
    screenId: SCREENS_IDS.SERVICE_GROUPS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Locations`,
    name: "locations",
    title: "locations",
    icon: <i class="fas fa-map-marker-alt" />,
    component: LocationsPage,
    screenId: SCREENS_IDS.LOCATIONS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/ServicePoints`,
    name: "service_points",
    title: "service_points",
    icon: <i class="fas fa-map-marker-alt" />,
    component: ServicePointsPage,
    screenId: SCREENS_IDS.SERVICE_POINTS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.COMMON_FOUNDATION}/Translation`,
    name: "translation",
    title: "translation",
    icon: <i className="fas fa-language" />,
    component: TranslationPage,
    screenId: SCREENS_IDS.TRANSLATION_SCREEN_ID,
  },
  {
    route: `/devexpressReport/`,
    name: "devexpressReport",
    icon: <i class="fas fa-file" />,
    component: DevexpressReportViewer,
    screenId: 80,
  },
  {
    route: `/Locale`,
    name: "preferences",
    title: "preferences",
    icon: <i className="fas fa-book" />,
    component: PreferencePage,
    screenId: 50,
  },
];
export default CommonFoundationRoutes;
