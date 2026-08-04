import { consoles } from "./consoles.reducers";
import { dashboard } from "./dashboard.reducers";
import { allMessages } from "./allMessages.reducers";
import { alertsSetup } from "./alertsSetup.reducers";
import { alertsHistory } from "./alertsHistory.reducers";
import { alertTemplates } from "./alertTemplates.reducers";
import { globalMessages } from "./globalMessages.reducers";
import { tcServiceGroups } from "./tcServiceGroups.reducer";
import { servicesAndRules } from "./servicesAndRules.reducers";
import { totalCareServicePoints } from "./servicePoints.reducers";
import { serviceAvailability } from "./serviceAvailability.reducers";
import { downtimeMessagesLists } from "./downtimeMessagesLists.reducers";
import { catalogueConfiguration } from "./catalogueConfiguration.reducers";
import { servicePointsUptimeBasic } from "./servicePointsUptimeBasic.reducers";
import { servicePointAvailability } from "./servicePointAvailability.reducers";
import { globalMessagesCategories } from "./globalMessagesCategories.reducers";
import { catalogueMessageConfiguration } from "./catalogueMessageConfiguration.reducers";

export default {
  consoles,
  dashboard,
  allMessages,
  alertsSetup,
  alertsHistory,
  globalMessages,
  alertTemplates,
  tcServiceGroups,
  servicesAndRules,
  serviceAvailability,
  downtimeMessagesLists,
  totalCareServicePoints,
  catalogueConfiguration,
  servicePointAvailability,
  globalMessagesCategories,
  servicePointsUptimeBasic,
  catalogueMessageConfiguration,
};
