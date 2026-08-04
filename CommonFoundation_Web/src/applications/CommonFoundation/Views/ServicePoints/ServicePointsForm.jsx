import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import {
  Nav,
  NavItem,
  NavLink,
  TabPane,
  Container,
  TabContent,
} from "reactstrap";
import { servicePointsActions } from "../../Redux/Actions";
import GeneralTab from "./Tabs/GeneralTab";
import ContactTab from "./Tabs/ContactTab";
import MachineTab from "./Tabs/MachinesTab";
import ServiceGroupsTab from "./Tabs/ServiceGroupsTab";

const TABS = {
  GENERAL: 1,
  MACHINE: 2,
  SERVICE_GROUPS: 3,
  CONTACT: 4,
};

let ServicePointsForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [activeTab, setActiveTab] = useState(TABS.GENERAL);
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
    }
  };
  const nextTab = () => {
    setActiveTab(activeTab + TABS.GENERAL);
  };
  const previousTab = () => {
    setActiveTab(activeTab - TABS.GENERAL);
  };

  const handleSubmit = () => {
    let values = props.formState;
    {
      let contactIds = [];
      let serviceGroupsIds = [];

      if (props.contact) {
        contactIds = props.contact.map((contact) => contact.id);
      }
      [...props.serviceGroups].forEach((serviceGroup) => {
        serviceGroupsIds = [...serviceGroupsIds, serviceGroup.id];
      });

      let object = {
        name: values.name,
        code: values.code,
        ipAddress: values.ipAddress,
        computerName: values.computerName,
        inactivationReasonId:
          values.inactivationReason && values.inactivationReason.id !== 0
            ? values.inactivationReason.id
            : null,
        locationId: values.location.id,
        holidayProfileId: values.holidayProfile.id,
        workingScheduleId: values.workingSchedule.id,
        machineId: props.machineDetail.id,
        inactivationDate: values.inactivationDate,
        servicePointGroupIds: serviceGroupsIds,
        isActivated: values.isActivated,
        isActive: values.isActive,
        contactIds: contactIds,
      };
      // update case
      if (props.model.id) {
        const updateObject = {
          ...props.model,
          ...object,
        };
        props.updateItem(props.model.id, { ...updateObject }, props.gridState);
      } else {
        props.addItem({ ...object }, props.gridState);
      }
    }
  };

  useEffect(() => {
    if (props.model.id) {
      props.getServiceGroups(props.model.id);
      props.getActivationHistory(props.model.id);
      props.getAssociatedContact(props.model.id);
      props.setFormState({ ...props.formState, ...props.model });
    }
    setActiveTab(TABS.GENERAL);
    //eslint-disable-next-line
  }, [props.model, props.tab]);

  return (
    <Container>
      {props.tab ? (
        <div className="tabs tabs_border_right">
          <div className="tabs__wrap">
            <Nav tabs className="mb-2 vertical__tab">
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.GENERAL,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.GENERAL)}
                >
                  {t("general")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.MACHINE,
                    disabled: !props.model.disabled || props.isMultiEditEnabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.MACHINE);
                  }}
                >
                  {t("machine")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.SERVICE_GROUPS,
                    disabled: !props.model.disabled || props.isMultiEditEnabled,
                  })}
                  onClick={() => toggleTab(TABS.SERVICE_GROUPS)}
                >
                  {t("service_groups")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.CONTACT,
                    disabled: !props.model.disabled || props.isMultiEditEnabled,
                  })}
                  onClick={() => toggleTab(TABS.CONTACT)}
                >
                  {t("contacts")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.GENERAL}>
                <GeneralTab nextTab={nextTab} {...props} />
              </TabPane>
              <TabPane tabId={TABS.MACHINE}>
                <MachineTab
                  nextTab={nextTab}
                  previousTab={previousTab}
                  {...props}
                />
              </TabPane>
              <TabPane tabId={TABS.SERVICE_GROUPS}>
                <ServiceGroupsTab
                  nextTab={nextTab}
                  previousTab={previousTab}
                  {...props}
                />
              </TabPane>
              <TabPane tabId={TABS.CONTACT}>
                <ContactTab
                  previousTab={previousTab}
                  onSubmit={handleSubmit}
                  {...props}
                />
              </TabPane>
            </TabContent>
          </div>
        </div>
      ) : (
        ""
      )}
    </Container>
  );
};

const mapStateToProps = (state) => {
  return {
    formState: state.servicePoints.formState,
    allLocation: state.location.allLocation,
    allHolidayProfiles: state.holidayProfiles.allHolidayProfiles,
    allWorkingSchedules: state.workingSchedules.allWorkingSchedules,
    allInactivationsReasons: state.globalData.AllInactivationReasons,
    machineDetail: state.machine.machineDetail,
    serviceGroups: state.servicePoints.serviceGroups,
    contact: state.servicePoints.contact,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    addItem: (data, gridState) =>
      dispatch(servicePointsActions.addItem(data, gridState)),
    updateItem: (id, data, gridState) =>
      dispatch(servicePointsActions.updateItem(id, data, gridState)),
    getServiceGroups: (id) =>
      dispatch(servicePointsActions.getServiceGroups(id)),
    getActivationHistory: (id) =>
      dispatch(servicePointsActions.getActivationHistory(id)),
    getAssociatedContact: (id) =>
      dispatch(servicePointsActions.getAssociatedContact(id)),
    setFormState: (data) => dispatch(servicePointsActions.setFormState(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServicePointsForm);
