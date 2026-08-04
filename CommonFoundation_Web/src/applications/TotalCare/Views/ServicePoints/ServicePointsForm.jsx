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
import MachineTab from "./Tabs/MachinesTab";
import ServicesRulesTab from "./Tabs/ServicesRulesTab";
import ServiceGroupsTab from "./Tabs/ServiceGroupsTab";
import CatalogueConfigurationTab from "./Tabs/CatalogueConfigurationTab";
import DowntimeCategoriesListTab from "./Tabs/DowntimeCategoriesListTab";
import { toast } from "react-toastify";
import { customToast } from "../../../../shared/utility";

const TABS = {
  MONITORING_CATALOGUE: 1,
  DOWNTIME_CATEGORY_LIST: 2,
  GENERAL: 3,
  MACHINE: 4,
  SERVICE_GROUPS: 5,
  SERVICE_RULES: 6,
};

const ServicePointsForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [activeTab, setActiveTab] = useState(TABS.MONITORING_CATALOGUE);
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
    }
  };
  const nextTab = () => {
    setActiveTab(activeTab + TABS.MONITORING_CATALOGUE);
  };
  const previousTab = () => {
    setActiveTab(activeTab - TABS.MONITORING_CATALOGUE);
  };

  const handleSubmit = () => {
    if (props.isMultiEditEnabled) {
      let selectedRowsIds = [];
      props.selectedRows.forEach((row) => {
        selectedRowsIds = [...selectedRowsIds, row.id];
      });
      // check null case to submit form
      if (
        props.selectedCatalogue === null &&
        props.selectedDowntimeCategory === null
      ) {
        customToast(t("please_select_atleast_one_field"), toast.TYPE.ERROR);
        return;
      }
      let dataToSend = {
        messageCatalogeId: props.selectedCatalogue
          ? props.selectedCatalogue.id
          : null,
        servicePointsIds: selectedRowsIds,
        downtimeMessageCategoryId: props.selectedDowntimeCategory
          ? props.selectedDowntimeCategory.id
          : null,
        applyChanges: props.selectedCatalogue !== null ? false : true,
      };
      props.multipleUpdateItem(dataToSend, props.gridState);
    } else {
      if (props.selectedCatalogue === null) {
        customToast(
          t("please_select_catalogue_configuration"),
          toast.TYPE.ERROR
        );
        return;
      }
      let values = props.formState;

      let serviceIds = [];
      let serviceGroupsIds = [];
      [...props.serviceGroups].forEach((serviceGroup) => {
        serviceGroupsIds = [...serviceGroupsIds, serviceGroup.id];
      });
      if (props.servicesRules) {
        serviceIds = props.servicesRules.map(
          (servicesRules) => servicesRules.id
        );
      }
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
        serviceIds: serviceIds,
        isActivated: values.isActivated,
        messageCatalogeId: props.selectedCatalogue.id,
        downtimeMessageCategoryId: props.selectedDowntimeCategory
          ? props.selectedDowntimeCategory.id
          : null,
      };
      // update case
      if (props.model.id) {
        const updateObject = {
          ...props.model,
          ...object,
        };
        props.updateItem(props.model.id, { ...updateObject }, props.gridState);
      }
    }
  };

  useEffect(() => {
    if (props.model.id) {
      props.getServiceGroups(props.model.id);
      props.getAssociatedServicesRules(props.model.id);
      props.getAllActivationHistory(props.model.id);
      props.setFormState({ ...props.formState, ...props.model });
    }
    setActiveTab(TABS.MONITORING_CATALOGUE);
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
                    active: activeTab === TABS.MONITORING_CATALOGUE,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.MONITORING_CATALOGUE)}
                >
                  {t("catalogue_configuration")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.DOWNTIME_CATEGORY_LIST,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.DOWNTIME_CATEGORY_LIST)}
                >
                  {t("downtime_categories_list")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.GENERAL,
                    disabled: !props.model.disabled || props.isMultiEditEnabled,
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
                    active: activeTab === TABS.SERVICE_RULES,
                    disabled: !props.model.disabled || props.isMultiEditEnabled,
                  })}
                  onClick={() => toggleTab(TABS.SERVICE_RULES)}
                >
                  {t("services_rules")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.MONITORING_CATALOGUE}>
                <CatalogueConfigurationTab nextTab={nextTab} {...props} />
              </TabPane>
              <TabPane tabId={TABS.DOWNTIME_CATEGORY_LIST}>
                <DowntimeCategoriesListTab
                  nextTab={nextTab}
                  previousTab={previousTab}
                  onSubmit={handleSubmit}
                  {...props}
                />
              </TabPane>
              <TabPane tabId={TABS.GENERAL}>
                <GeneralTab
                  nextTab={nextTab}
                  previousTab={previousTab}
                  {...props}
                />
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
              <TabPane tabId={TABS.SERVICE_RULES}>
                <ServicesRulesTab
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
    formState: state.totalCareServicePoints.formState,
    machineDetail: state.totalCareServicePoints.machineDetail,
    serviceGroups: state.totalCareServicePoints.serviceGroups,
    selectedRows: state.system.selectedRows,
    selectedCatalogue: state.totalCareServicePoints.selectedCatalogue,
    selectedDowntimeCategory:
      state.totalCareServicePoints.selectedDowntimeCategory,
    servicesRules: state.totalCareServicePoints.servicesRules,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    updateItem: (id, data, gridState) =>
      dispatch(servicePointsActions.updateItem(id, data, gridState)),
    multipleUpdateItem: (data, gridState) =>
      dispatch(servicePointsActions.multipleUpdateItem(data, gridState)),
    getServiceGroups: (id) =>
      dispatch(servicePointsActions.getServiceGroups(id)),
    getAllActivationHistory: (id) =>
      dispatch(servicePointsActions.getAllActivationHistory(id)),
    getAssociatedServicesRules: (id) =>
      dispatch(servicePointsActions.getAssociatedServicesRules(id)),
    setFormState: (data) => dispatch(servicePointsActions.setFormState(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServicePointsForm);
