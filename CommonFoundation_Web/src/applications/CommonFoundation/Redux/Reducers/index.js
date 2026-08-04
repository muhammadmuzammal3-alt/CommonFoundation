import { user } from "./user.reducer";
import { role } from "./role.reducer";
import { machine } from "./machine.reducer";
import { vendors } from "./vendors.reducer";
import { contacts } from "./contacts.reducer";
import { location } from "./location.reducer";
import { userGroup } from "./userGroup.reducer";
import { userTypes } from "./userTypes.reducer";
import { peripherals } from "./peripherals.reducer";
import { translation } from "./translation.reducer";
import { organization } from "./organization.reducer";
import { servicePoints } from "./servicePoints.reducer";
import { serviceGroups } from "./serviceGroups.reducer";
import { machineModels } from "./machineModels.reducer";
import { machineFamilies } from "./machineFamilies.reducer";
import { holidayProfiles } from "./holidayProfiles.reducer";
import { workingSchedules } from "./workingSchedules.reducer";
import { peripheralsTypes } from "./peripheralsTypes.reducer";
import { organizationTypes } from "./organizationTypes.reducer";
import { machineConfiguration } from "./machineConfiguration.reducer";

export default {
  role,
  user,
  machine,
  vendors,
  contacts,
  location,
  userTypes,
  userGroup,
  peripherals,
  translation,
  organization,
  serviceGroups,
  servicePoints,
  machineModels,
  holidayProfiles,
  machineFamilies,
  peripheralsTypes,
  workingSchedules,
  organizationTypes,
  machineConfiguration,
};
