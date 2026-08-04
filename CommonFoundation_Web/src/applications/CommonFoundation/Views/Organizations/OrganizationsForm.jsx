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
import { organizationActions } from "../../Redux/Actions";

const TABS = {
  GENERAL: 1,
  CONTACT: 2,
};
const OrganizationForm = (props) => {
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

    let dataToSend = {
      name: values.name,
      email: values.email,
      dateFormatId: values.dateFormat.id,
      allowedDomains: values.allowedDomains,
      decimalSeparatorId: values.decimalSeparator.id,
      organizationTypeId: values.organizationType.id,
      thousandSeparatorId: values.thousandSeparator.id,
      contactIds: contactIds,
    };
    let formdata = new FormData();
    // update case
    if (props.model.id) {
      dataToSend = {
        ...dataToSend,
        id: props.model.id,
        isActive: true,
        smsAlertId: props.model.smsAlertId,
        emailAlertId: props.model.emailAlertId,
        viberAlertId: props.model.viberAlertId,
      };
      formdata.append("model", JSON.stringify(dataToSend));
      props.updateItem(props.model.id, formdata, props.gridState);
    } //add case
    else {
      formdata.append("model", JSON.stringify(dataToSend));
      props.addItem(formdata, props.gridState);
    }
  };

  useEffect(() => {
    if (props.model.id) {
      props.getAssociatedContact(props.model.id);
      const {
        communicationChannelEmail,
        communicationChannelSms,
        communicationChannelViber,
        ...object
      } = props.model;

      const obj = {
        ...(communicationChannelSms && {
          communicationChannelSms: communicationChannelSms,
        }),
        ...(communicationChannelEmail && {
          communicationChannelEmail: communicationChannelEmail,
        }),
        ...(communicationChannelViber && {
          communicationChannelViber: communicationChannelViber,
        }),
        ...object,
      };

      props.setFormState({
        ...props.formState,
        ...obj,
      });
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
  formState: state.organization.formState,
  contact: state.organization.contact,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(organizationActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(organizationActions.updateItem(id, data, gridState)),
  getAssociatedContact: (id) =>
    dispatch(organizationActions.getAssociatedContact(id)),
  setFormState: (data) => dispatch(organizationActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(OrganizationForm);
