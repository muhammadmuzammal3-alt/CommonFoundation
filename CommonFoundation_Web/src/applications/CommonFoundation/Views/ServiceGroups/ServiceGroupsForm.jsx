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
import GeneralTab from "./Tabs/GeneralTab";
import ContactTab from "./Tabs/ContactTab";
import UserGroupsTab from "./Tabs/UserGroupsTab";
import ServicePointsTab from "./Tabs/ServicePointsTab";
import { serviceGroupsActions } from "../../Redux/Actions";

const TABS = {
  GENERAL: 1,
  SERVICE_POINTS: 2,
  USER_GROUPS: 3,
  CONTACT: 4,
};

const ServiceGroupsForm = (props) => {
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
    let contactIds = [];
    let userGroups = [];
    let servicePoints = [];

    if (props.contact) {
      contactIds = props.contact.map((contact) => contact.id);
    }
    if (props.userGroups) {
      userGroups = props.userGroups.map((userGroup) => userGroup.id);
    }
    if (props.servicePoints) {
      servicePoints = props.servicePoints.map(
        (servicePoint) => servicePoint.id
      );
    }

    const object = {
      ...props.model,
      ...props.formState,
      servicePointIds: servicePoints,
      userGroupIds: userGroups,
      contactIds: contactIds,
    };
    // update case
    if (props.model.id) {
      props.updateItem(props.model.id, { ...object }, props.gridState);
    } else {
      props.addItem({ ...object }, props.gridState);
    }
  };

  useEffect(() => {
    if (props.model.id) {
      props.getServicePoints(props.model.id);
      props.getAssociatedContact(props.model.id);
      props.getAssociatedUserGroups(props.model.id);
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
                    active: activeTab === TABS.SERVICE_POINTS,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.SERVICE_POINTS);
                  }}
                >
                  {t("service_points")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.USER_GROUPS,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.USER_GROUPS)}
                >
                  {t("user_groups")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.CONTACT,
                    disabled: !props.model.disabled,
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
              <TabPane tabId={TABS.SERVICE_POINTS}>
                <ServicePointsTab
                  nextTab={nextTab}
                  previousTab={previousTab}
                  {...props}
                />
              </TabPane>
              <TabPane tabId={TABS.USER_GROUPS}>
                <UserGroupsTab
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

const mapStateToProps = (state) => ({
  formState: state.serviceGroups.formState,
  userGroups: state.serviceGroups.userGroups,
  servicePoints: state.serviceGroups.servicePoints,
  contact: state.serviceGroups.contact,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(serviceGroupsActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(serviceGroupsActions.updateItem(id, data, gridState)),
  getServicePoints: (id) => dispatch(serviceGroupsActions.getServicePoints(id)),
  getAssociatedUserGroups: (id) =>
    dispatch(serviceGroupsActions.getAssociatedUserGroups(id)),
  getAssociatedContact: (id) =>
    dispatch(serviceGroupsActions.getAssociatedContact(id)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServiceGroupsForm);
