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
import ImagesTab from "./Tabs/ImagesTab";
import GeneralTab from "./Tabs/GeneralTab";
import { machineActions } from "../../Redux/Actions";

const TABS = {
  GENERAL: 1,
  IMAGES: 2,
};

const MachineForm = (props) => {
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

    let dataToSend = {
      serialNumber: values.serialNumber,
      productionDate: values.productionDate,
      imagePaths: props.machineImages,
      configId: props.machineConfigurationDetail.id,
    };

    // add bulk case
    if (props.isBulkAdd) {
      const { serialNumber, ...rest } = dataToSend;
      props.addBulkItems(
        { ...rest, serialNumberList: values.serialNumberList },
        props.gridState
      );
    }
    // update case
    else if (props.model.id) {
      const updateObject = { ...props.model, ...dataToSend };
      props.updateItem(props.model.id, { ...updateObject }, props.gridState);
    } else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    if (props.model.id) {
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
                    active: activeTab === TABS.IMAGES,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.IMAGES);
                  }}
                >
                  {t("images")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.GENERAL}>
                <GeneralTab nextTab={nextTab} {...props} />
              </TabPane>
              <TabPane tabId={TABS.IMAGES}>
                <ImagesTab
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
  formState: state.machine.formState,
  machineImages: state.machine.machineImages,
  machineConfigurationDetail:
    state.machineConfiguration.machineConfigurationDetail,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(machineActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(machineActions.updateItem(id, data, gridState)),
  addBulkItems: (data, gridState) =>
    dispatch(machineActions.addBulkItems(data, gridState)),
  setFormState: (data) => dispatch(machineActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(MachineForm);
