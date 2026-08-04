import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import {
  Container,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
} from "reactstrap";
import RulesTab from "./Tabs/RulesTab";
import ServicePointsTab from "./Tabs/ServicePointsTab";
import ServicePointsGroupsTab from "./Tabs/ServicePointsGroupsTab";
import ServiceConfigurationTab from "./Tabs/ServiceConfigurationTab";
import { servicesAndRulesActions } from "../../Redux/Actions";

const TABS = {
  SERVICE_CONFIGURATION: 1,
  RULES: 2,
  SERVICE_POINTS: 3,
  SERVICE_POINTS_GROUPS: 4,
};

const ServicesAndRulesForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [activeTab, setActiveTab] = useState(TABS.SERVICE_CONFIGURATION);
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
    }
  };
  const nextTab = () => {
    setActiveTab(activeTab + TABS.SERVICE_CONFIGURATION);
  };
  const previousTab = () => {
    setActiveTab(activeTab - TABS.SERVICE_CONFIGURATION);
  };

  const handleSubmit = () => {
    let servicePointsIds = [];
    let servicePointGroupsIds = [];
    let servicesRules = [];

    if (props.formState.servicePoints) {
      servicePointsIds = props.formState.servicePoints.map(
        (servicePoint) => servicePoint.id
      );
    }
    if (props.formState.servicePointsGroups) {
      servicePointGroupsIds = props.formState.servicePointsGroups.map(
        (servicePointsGroups) => servicePointsGroups.id
      );
    }
    if (props.formState.servicesRules) {
      // eslint-disable-next-line
      props.formState.servicesRules.map((x) => {
        servicesRules = [
          ...servicesRules,
          {
            ruleName: x.ruleName,
            description: x.description,
            messageRelation: x.messageRelation,
            messagesIds: x.messages.map((i) => i.id),
            messageCategoriesIds: x.messageCategories.map((i) => i.id),
          },
        ];
      });
    }

    let dataToSend = {
      serviceName: props.formState.serviceName,
      description: props.formState.description,
      isCritical: props.formState.isCritical,
      isActive: props.formState.isActive,
      servicePointsIds: servicePointsIds,
      servicePointGroupsIds: servicePointGroupsIds,
      servicesRules: servicesRules,
      workingScheduleId: props.formState.workingSchedule
        ? props.formState.workingSchedule.id
        : null,
    };

    // update case
    if (props.model.id) {
      props.updateItem(
        props.model.id,
        { ...props.model, ...dataToSend },
        props.gridState
      );
    } //add case
    else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    if (props.model.id) {
      props.getAssociatedRules(props.model.id);
      props.getAssociatedServicePoints(props.model.id);
      props.getAssociatedServicePointsGroups(props.model.id);
      props.setFormState({ ...props.formState, ...props.model });
    }
    setActiveTab(TABS.SERVICE_CONFIGURATION);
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
                    active: activeTab === TABS.SERVICE_CONFIGURATION,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.SERVICE_CONFIGURATION)}
                >
                  {t("service_configuration")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.RULES,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.RULES);
                    props.setFormState({ ...props.formState });
                  }}
                >
                  {t("rules")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.SERVICE_POINTS,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.SERVICE_POINTS)}
                >
                  {t("service_points")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.SERVICE_POINTS_GROUPS,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.SERVICE_POINTS_GROUPS)}
                >
                  {t("service_points_groups")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.SERVICE_CONFIGURATION}>
                <ServiceConfigurationTab nextTab={nextTab} {...props} />
              </TabPane>
              <TabPane tabId={TABS.RULES}>
                <RulesTab
                  nextTab={nextTab}
                  previousTab={previousTab}
                  {...props}
                />
              </TabPane>
              <TabPane tabId={TABS.SERVICE_POINTS}>
                <ServicePointsTab
                  nextTab={nextTab}
                  previousTab={previousTab}
                  {...props}
                />
              </TabPane>
              <TabPane tabId={TABS.SERVICE_POINTS_GROUPS}>
                <ServicePointsGroupsTab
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

const mapStateToProps = (state) => ({
  formState: state.servicesAndRules.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(servicesAndRulesActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(servicesAndRulesActions.updateItem(id, data, gridState)),
  getAssociatedRules: (id) =>
    dispatch(servicesAndRulesActions.getAssociatedRules(id)),
  getAssociatedServicePoints: (id) =>
    dispatch(servicesAndRulesActions.getAssociatedServicePoints(id)),
  getAssociatedServicePointsGroups: (id) =>
    dispatch(servicesAndRulesActions.getAssociatedServicePointsGroups(id)),
  setFormState: (data) => dispatch(servicesAndRulesActions.setFormState(data)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ServicesAndRulesForm);
