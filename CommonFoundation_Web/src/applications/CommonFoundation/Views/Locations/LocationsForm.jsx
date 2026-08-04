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
import { locationActions } from "../../Redux/Actions";
import GeneralTab from "./Tabs/GeneralTab";
import ContactTab from "./Tabs/ContactTab";
import ConfigurationTab from "./Tabs/ConfigurationTab";

const TABS = {
  GENERAL: 1,
  CONFIGURATION: 2,
  CONTACT: 3,
};

const LocationForm = (props) => {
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

    let contactIds = [];
    [...props.contact].forEach((contact) => {
      contactIds = [...contactIds, contact.id];
    });

    const dataToSend = {
      address: {
        countryName: values.address.countryName,
        cityName: values.address.cityName,
        streetName: values.address.streetName,
        streetNumber: values.address.streetNumber,
        stateProvinceRegion: values.address.stateProvinceRegion,
        postCode: values.address.postCode,
        latitude: values.address.latitude,
        longitude: values.address.longitude,
        countryCode: values.address.countryCode,
      },
      holidayProfileId: values.holidayProfile ? values.holidayProfile.id : null,
      organizationId: values.organization ? values.organization.id : null,
      workingScheduleId: values.workingSchedule
        ? values.workingSchedule.id
        : null,
      isActive: values.address.isActive,
      contactIds: contactIds,
    };
    // update case
    if (props.model.id) {
      const updateObject = {
        ...dataToSend,
        address: {
          ...dataToSend.address,
          id: props.model.addressId,
        },
      };
      props.updateItem(
        props.model.id,
        {
          ...props.model,
          ...updateObject,
        },
        props.gridState
      );
    } else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    if (props.model.id) {
      props.setFormState({ ...props.formState, ...props.model });
      props.getAssociatedContact(props.model.id);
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
                    active: activeTab === TABS.CONFIGURATION,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.CONFIGURATION)}
                >
                  {t("configuration")}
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
              <TabPane tabId={TABS.CONFIGURATION}>
                <div>
                  <ConfigurationTab
                    nextTab={nextTab}
                    previousTab={previousTab}
                    {...props}
                  />
                </div>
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
    formState: state.location.formState,
    contact: state.location.contact,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(locationActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(locationActions.updateItem(id, data, gridState)),
  getAssociatedContact: (id) =>
    dispatch(locationActions.getAssociatedContact(id)),
  setFormState: (data) => dispatch(locationActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(LocationForm);
