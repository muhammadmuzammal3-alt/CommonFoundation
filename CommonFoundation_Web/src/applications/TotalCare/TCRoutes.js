import React from "react";
import AllMessagesPage from "./Views/AllMessages/AllMessagesPage";
import GlobalMessagesCatogriesPage from "./Views/GlobalMessagesCatogries/GlobalMessagesCatogries";
import CatalogueConfigurationPage from "./Views/CatalogueConfiguration/CatalogueConfigurationPage";
import CatalogueMessageConfigurationPage from "./Views/CatalogueMessageConfiguration/CatalogueMessageConfigurationPage";
import GlobalMessagesPage from "./Views/GlobalMessages/GlobalMessagesPage";
import ServicePointsPage from "./Views/ServicePoints/ServicePointsPage";
import ServiceGroupsPage from "./Views/ServiceGroups/ServiceGroupsPage";
import ConsolesPage from "./Views/Consoles/ConsolesPage";
import Dashboard from "./Views/Dashboard/Dashboard";
import ServiesAndRulesPage from "./Views/ServicesAndRules/ServiesAndRulesPage";
import PreferencePage from "../CommonFoundation/Views/Preferences/PreferencePage";
import DevexpressReportViewer from "../../shared/components/DevexpressReportViewer/DevexpressReportViewer";
import DefaultScreen from "./Views/DefaultScreen/DefaultScreen";
import { routesExtensions } from "../../constants";
import { SCREENS_IDS } from "../../system/global-enums";
import DowntimeMessagesListsPage from "./Views/DowntimeMessagesLists/DowntimeMessagesListsPage";
import ServicePointUptimeBasicPage from "./Views/ServicePointsUptimeBasic/ServicePointUptimeBasicPage";
import ServiceAvailabilityPage from "./Views/ServiceAvailability/ServiceAvailabilityPage";
import ServicePointAvailabilityPage from "./Views/ServicePointAvailability/ServicePointAvailabilityPage";
import AlertTemplatesPage from "./Views/AlertTemplates/AlertTemplatesPage";
import AlertsSetupPage from "./Views/AlertsSetup/AlertsSetupPage";
import AlertsHistoryPage from "./Views/AlertsHistory/AlertsHistoryPage";

const TotalCareRoutes = [
  {
    route: `/${routesExtensions.TOTAL_CARE}/home`,
    name: "home",
    title: "home",
    icon: <i className="fas fa-book" />,
    component: DefaultScreen,
    screenId: 75,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/serviceAndRules`,
    name: "services_and_rules",
    title: "services_and_rules",
    icon: <i className="fas fa-cog" />,
    component: ServiesAndRulesPage,
    screenId: SCREENS_IDS.SERVICES_AND_RULES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/Dashboard`,
    name: "tc_dashboard",
    title: "tc_dashboard",
    icon: <i className="fas fa-home" />,
    component: Dashboard,
    screenId: SCREENS_IDS.TC_DASHBOARD_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/GlobalMessages`,
    name: "global_messages",
    title: "global_messages",
    icon: <i className="fas fa-envelope" aria-hidden="true" />,
    component: GlobalMessagesPage,
    screenId: SCREENS_IDS.GLOBAL_MESSAGES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/GlobalMessagesCatogories`,
    name: "global_categories",
    title: "global_categories",
    icon: <i className="fas fa-folder" />,
    component: GlobalMessagesCatogriesPage,
    screenId: SCREENS_IDS.GLOBAL_MESSAGES_CATOGRIES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/MonitoringCatalogues`,
    name: "catalogue_configuration",
    title: "catalogue_configurations",
    icon: <i className="fas fa-envelope" aria-hidden="true" />,
    component: CatalogueConfigurationPage,
    screenId: SCREENS_IDS.CATALOGUE_CONFIGURATION_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/SourceMessages`,
    name: "catalogue_message_configuration",
    title: "catalogue_message_configurations",
    icon: <i className="fas fa-envelope" aria-hidden="true" />,
    component: CatalogueMessageConfigurationPage,
    screenId: SCREENS_IDS.CATALOGUE_MESSAGE_CONFIGURATION_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/ServicePoints`,
    name: "tc_service_points",
    title: "tc_service_points",
    icon: <i className="fas fa-map-marker-alt" />,
    component: ServicePointsPage,
    screenId: SCREENS_IDS.TC_SERVICE_POINTS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/ServiceGroups`,
    name: "service_point_groups",
    title: "service_groups",
    icon: <i class="fas fa-map-marker-alt" />,
    component: ServiceGroupsPage,
    screenId: SCREENS_IDS.SERVICE_GROUPS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/Consoles`,
    name: "consoles",
    title: "monitoring_consoles",
    icon: <i className="fas fa-cog" />,
    component: ConsolesPage,
    screenId: SCREENS_IDS.CONSOLES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/AllMessages`,
    name: "all_messages",
    title: "all_messages",
    icon: <i className="fas fa-envelope" aria-hidden="true" />,
    component: AllMessagesPage,
    screenId: SCREENS_IDS.ALL_MESSAGES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/downtimeMessagesLists`,
    name: "downtime_messages_lists",
    title: "downtime_messages_lists",
    icon: <i className="fas fa-home" />,
    component: DowntimeMessagesListsPage,
    screenId: SCREENS_IDS.DOWNTIME_MESSAGES_LISTS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/SpUptimeBasic`,
    name: "sp_uptime_basic",
    title: "sp_uptime_basic",
    icon: <i className="fas fa-home" />,
    component: ServicePointUptimeBasicPage,
    screenId: SCREENS_IDS.SP_UPTIME_BASIC_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/ServiceAvailability`,
    name: "service_availability",
    title: "service_availability",
    icon: <i className="fas fa-home" />,
    component: ServiceAvailabilityPage,
    screenId: SCREENS_IDS.SERVICE_AVAILABILITY_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/SPAvailability`,
    name: "sp_availability",
    title: "sp_availability",
    icon: <i className="fas fa-home" />,
    component: ServicePointAvailabilityPage,
    screenId: SCREENS_IDS.SERVICE_POINT_AVAILABILITY_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/AlertTemplates`,
    name: "alert_templates",
    title: "alert_templates",
    icon: <i className="fas fa-bell" />,
    component: AlertTemplatesPage,
    screenId: SCREENS_IDS.ALERT_TEMPLATES_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/AlertsSetup`,
    name: "alerts_setup",
    title: "alerts_setup",
    icon: <i className="fas fa-bell" />,
    component: AlertsSetupPage,
    screenId: SCREENS_IDS.ALERTS_SETUP_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TOTAL_CARE}/AlertsHistory`,
    name: "alerts_history",
    title: "alerts_history",
    icon: <i className="fas fa-bell" />,
    component: AlertsHistoryPage,
    screenId: SCREENS_IDS.ALERTS_HISTORY_SCREEN_ID,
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
export default TotalCareRoutes;
