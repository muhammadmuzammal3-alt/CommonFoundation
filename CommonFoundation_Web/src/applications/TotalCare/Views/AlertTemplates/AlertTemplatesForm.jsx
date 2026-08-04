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
import { alertTemplatesActions } from "../../Redux/Actions";
import TemplateSetupTab from "./Tabs/TemplateSetupTab";
import TemplateFormatTab from "./Tabs/TemplateFormatTab";

const TABS = {
  TEMPLATE_SETUP: 1,
  TEMPLATE_FORMAT: 2,
};

const AlertTemplatesForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [activeTab, setActiveTab] = useState(TABS.TEMPLATE_SETUP);
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
    }
  };
  const nextTab = () => {
    setActiveTab(activeTab + TABS.TEMPLATE_SETUP);
  };
  const previousTab = () => {
    setActiveTab(activeTab - TABS.TEMPLATE_SETUP);
  };

  useEffect(() => {
    if (props.model.id) {
      props.setFormState({ ...props.formState, ...props.model });
    }
    setActiveTab(TABS.TEMPLATE_SETUP);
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
                    active: activeTab === TABS.TEMPLATE_SETUP,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.TEMPLATE_SETUP)}
                >
                  {t("alert_templates_template_setup")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.TEMPLATE_FORMAT,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.TEMPLATE_FORMAT);
                  }}
                >
                  {t("alert_templates_template_format")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.TEMPLATE_SETUP}>
                <TemplateSetupTab {...props} nextTab={nextTab} />
              </TabPane>
              <TabPane tabId={TABS.TEMPLATE_FORMAT}>
                <TemplateFormatTab {...props} previousTab={previousTab} />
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
  formState: state.alertTemplates.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(alertTemplatesActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(AlertTemplatesForm);
