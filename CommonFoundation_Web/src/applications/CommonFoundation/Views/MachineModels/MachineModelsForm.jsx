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
import PeripheralsTab from "./Tabs/PeripheralsTab";
import { machineModelsActions } from "../../Redux/Actions";

const TABS = {
  GENERAL: 1,
  PERIPHERALS: 2,
};

let MachineModelsForm = (props) => {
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

    let formdata = new FormData();

    formdata.append("machineFamilyId", values.machineFamily.id);
    formdata.append("code", values.code);
    formdata.append("name", values.name);

    [...values.image].forEach((img) => {
      formdata.append(img.name, img);
    });

    [...props.machineModelPeripherals].forEach((Peripheral) => {
      formdata.append("machineModelPeripheralIds", Peripheral.id);
    });

    //update case
    if (props.model.id) {
      formdata.append("id", props.model.id);
      formdata.append("isActive", true);
      props.updateItem(props.model.id, formdata, props.gridState);
    }
    //save case
    else {
      props.addItem(formdata, props.gridState);
    }
  };

  useEffect(() => {
    if (props.model.id) {
      props.getAllPeripherals(props.model.id);
      props.getAllImages(props.model.id);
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
                    active: activeTab === TABS.PERIPHERALS,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.PERIPHERALS);
                  }}
                >
                  {t("peripherals")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.GENERAL}>
                <GeneralTab nextTab={nextTab} {...props} />
              </TabPane>
              <TabPane tabId={TABS.PERIPHERALS}>
                <PeripheralsTab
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
    rtl: state.rtl,
    formState: state.machineModels.formState,
    machineModelPeripherals: state.machineModels.machineModelPeripherals,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    addItem: (data, gridState) =>
      dispatch(machineModelsActions.addItem(data, gridState)),
    updateItem: (id, data, gridState) =>
      dispatch(machineModelsActions.updateItem(id, data, gridState)),
    getAllPeripherals: (id) =>
      dispatch(machineModelsActions.getAllPeripherals(id)),
    getAllImages: (id) => dispatch(machineModelsActions.getAllImages(id)),
    setFormState: (data) => dispatch(machineModelsActions.setFormState(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(MachineModelsForm);
