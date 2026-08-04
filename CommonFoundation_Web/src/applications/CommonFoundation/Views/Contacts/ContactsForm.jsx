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
import LocationsTab from "./Tabs/LocationsTab";
import ServicePointsTab from "./Tabs/ServicePointsTab";
import ServicePointGroupsTab from "./Tabs/ServicePointGroupsTab";
import { contactsActions } from "../../Redux/Actions";

const TABS = {
  GENERAL: 1,
  LOCATIONS: 2,
  SERVICE_POINTS: 3,
  SERVICE_POINT_GROUPS: 4,
};

const ContactsForm = (props) => {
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

    let locations = [];
    let servicePoints = [];
    let servicePointGroups = [];

    if (props.locations) {
      locations = props.locations.map((location) => location.id);
    }
    if (props.servicePoints) {
      servicePoints = props.servicePoints.map(
        (servicePoint) => servicePoint.id
      );
    }
    if (props.servicePointGroups) {
      servicePointGroups = props.servicePointGroups.map(
        (servicePointGroup) => servicePointGroup.id
      );
    }
    const object = {
      name: values.name,
      surname: values.surname,
      email: values.email,
      telephone: values.telephone,
      mobile: values.mobile,
      status: values.status,
      contactTypeIds: values.contactTypes,
      organizationIds: values.organizations.map(
        (organization) => organization.id
      ),
      locationIds: locations,
      servicePointIds: servicePoints,
      servicePointGroupIds: servicePointGroups,
      isActive: values.isActive,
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
  };

  useEffect(() => {
    if (props.tab && props.model.id) {
      props.getAssociatedLocations(props.model.id);
      props.getAssociatedServicePoints(props.model.id);
      props.getAssociatedServicePointGroups(props.model.id);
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
                    active: activeTab === TABS.LOCATIONS,
                    disabled: !props.model.disabled || props.isMultiEditEnabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.LOCATIONS);
                  }}
                >
                  {t("locations")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.SERVICE_POINTS,
                    disabled: !props.model.disabled || props.isMultiEditEnabled,
                  })}
                  onClick={() => toggleTab(TABS.SERVICE_POINTS)}
                >
                  {t("service_points")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.SERVICE_POINT_GROUPS,
                    disabled: !props.model.disabled || props.isMultiEditEnabled,
                  })}
                  onClick={() => toggleTab(TABS.SERVICE_POINT_GROUPS)}
                >
                  {t("service_groups")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.GENERAL}>
                <GeneralTab nextTab={nextTab} {...props} />
              </TabPane>
              <TabPane tabId={TABS.LOCATIONS}>
                <LocationsTab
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
              <TabPane tabId={TABS.SERVICE_POINT_GROUPS}>
                <ServicePointGroupsTab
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
  formState: state.contacts.formState,
  locations: state.contacts.locations,
  servicePoints: state.contacts.servicePoints,
  servicePointGroups: state.contacts.servicePointGroups,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(contactsActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(contactsActions.updateItem(id, data, gridState)),
  getAssociatedLocations: (id) =>
    dispatch(contactsActions.getAssociatedLocations(id)),
  getAssociatedServicePoints: (id) =>
    dispatch(contactsActions.getAssociatedServicePoints(id)),
  getAssociatedServicePointGroups: (id) =>
    dispatch(contactsActions.getAssociatedServicePointGroups(id)),
  setFormState: (data) => dispatch(contactsActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ContactsForm);
