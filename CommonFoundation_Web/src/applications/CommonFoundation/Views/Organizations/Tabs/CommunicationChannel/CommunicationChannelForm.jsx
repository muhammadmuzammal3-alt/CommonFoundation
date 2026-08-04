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
import SmsTab from "./SmsTab";
import EmailTab from "./EmailTab";
import ViberTab from "./ViberTab";
import { systemActions, organizationActions } from "../../../../Redux/Actions";

const TABS = {
  EMAIL: 1,
  SMS: 2,
  VIBER: 3,
};

const CommunicationChannelForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [activeTab, setActiveTab] = useState(TABS.EMAIL);
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
    }
  };

  useEffect(() => {
    setActiveTab(TABS.EMAIL);
    //eslint-disable-next-line
  }, [props.model, props.tab]);

  //Used to close Form  Modal automatically on successfully submit.
  useEffect(() => {
    if (!props.isModalViewFormCloseValue) {
      if (activeTab === TABS.VIBER) {
        props.toggleTab("organizationsTab");
      } else {
        setActiveTab(activeTab + TABS.EMAIL);
      }
    }
    props.isModalViewFormClose(true);
    //eslint-disable-next-line
  }, [props.isModalViewFormCloseValue]);

  return (
    <Container>
      {props.activeTab === "communicationChannelsTab" ? (
        <div className="tabs tabs_border_right">
          <div className="tabs__wrap">
            <Nav tabs className="mb-2 vertical__tab">
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.EMAIL,
                  })}
                  onClick={() => toggleTab(TABS.EMAIL)}
                >
                  {t("organization_channel_email")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.SMS,
                  })}
                  onClick={() => {
                    toggleTab(TABS.SMS);
                  }}
                >
                  {t("organization_channel_sms")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.VIBER,
                  })}
                  onClick={() => {
                    toggleTab(TABS.VIBER);
                  }}
                >
                  {t("organization_channel_viber")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.EMAIL}>
                <EmailTab {...props} />
              </TabPane>
              <TabPane tabId={TABS.SMS}>
                <SmsTab {...props} />
              </TabPane>
              <TabPane tabId={TABS.VIBER}>
                <ViberTab {...props} />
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
  formState: state.alertsSetup.formState,
  isModalViewFormCloseValue: state.system.isModalViewFormCloseValue,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(organizationActions.setFormState(data)),
  isModalViewFormClose: (flag) =>
    dispatch(systemActions.isModalViewFormClose(flag)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(CommunicationChannelForm);
