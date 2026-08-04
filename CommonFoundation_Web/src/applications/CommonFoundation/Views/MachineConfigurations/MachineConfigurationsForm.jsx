import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import Select from "react-select";
import LoadingIcon from "mdi-react/LoadingIcon";
import {
  Row,
  Container,
  Col,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
  Button,
} from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  machineConfigurationActions,
  machineModelsActions,
} from "../../Redux/Actions";
import { machineConfigurationConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";
import PeripheralsTab from "./Tabs/PeripheralsTab";
import ImageTab from "./Tabs/ImagesTab";
import { toast } from "react-toastify";
import { customToast } from "../../../../shared/utility";
import {
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = machineConfigurationConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const MachineConfigurationForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedMachineModel, setSelectedMachineModel] = useState(
    props.model.machineModel
  );

  const [activeTab, setActiveTab] = useState("generalTab");

  const toggle = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  useEffect(() => {
    if (props.model.id) {
      props.getMachineConfigurationPeripherals(props.model.id);
      props.getMachineConfigurationImages(props.model.id);
    }
    //eslint-disable-next-line
  }, []);

  const handleSubmit = (event, values) => {
    if (selectedMachineModel === null && selectedMachineModel === undefined) {
      customToast(t("please_select_machine_model"), toast.TYPE.ERROR);
      return;
    }
    let peripheralIds = [];
    [...props.machineConfigurationPeripherals].forEach((Peripheral) => {
      peripheralIds = [...peripheralIds, Peripheral.id];
    });
    let object = {
      machineModelId: selectedMachineModel.id,
      peripheralIds,
      imagePaths: props.machineConfigurationImages,
      ...values,
    };
    // update case
    if (props.model.id) {
      props.updateItem(
        props.model.id,
        { ...props.model, ...object },
        props.gridState
      );
    } else {
      props.addItem({ ...object }, props.gridState);
    }
  };

  useEffect(() => {
    if (selectedMachineModel !== null) {
      props.getMachineModelPeripheral(selectedMachineModel.id);
      props.getMachineModelImages(selectedMachineModel.id);
      props.setMachineConfigurationPeripherals([]);
      props.setMachineConfigurationImages([]);
    }

    //eslint-disable-next-line
  }, [selectedMachineModel]);

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "generalTab",
                })}
                onClick={() => {
                  toggle("generalTab");
                }}
              >
                {t("general")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "peripheralsTab",
                })}
                onClick={() => {
                  toggle("peripheralsTab");
                }}
              >
                {t("peripherals")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "imagesTab",
                })}
                onClick={() => {
                  toggle("imagesTab");
                }}
              >
                {t("images")}
              </NavLink>
            </NavItem>
          </Nav>

          <TabContent activeTab={activeTab}>
            <TabPane
              tabId="generalTab"
              className="form-height overflow-y hide-x"
            >
              <AvForm
                id="machineConfigurationForm"
                className="form"
                onValidSubmit={handleSubmit}
              >
                <div className="outer-div row ">
                  <FormInputWrapper
                    isRequired
                    label="machine_configuration_name"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_name"
                  >
                    <AvField
                      required
                      type="text"
                      maxLength="50"
                      name="name"
                      className="input-height"
                      value={props.model.name}
                      disabled={props.model.disabled}
                      errorMessage={t("configurational_data_field")}
                      validate={{
                        required: { value: true },
                        pattern: {
                          value: /^[^!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?`~]+$/,
                        },
                      }}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="machine_configuration_code"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_code"
                  >
                    <AvField
                      required
                      type="text"
                      maxLength="50"
                      name="code"
                      className="input-height"
                      value={props.model.code}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="machine_models"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_machineModelId"
                  >
                    <Select
                      name="machineModelId"
                      options={props.machineModels.allMachineModels}
                      value={selectedMachineModel}
                      onChange={(e) => {
                        setSelectedMachineModel(e);
                      }}
                      onBlur={(e) =>
                        checkOnBlurValidation(e, selectedMachineModel, 0)
                      }
                      maxMenuHeight={200}
                      getOptionLabel={(x) => x.name}
                      getOptionValue={(x) => x.id}
                      className="react-select"
                      placeholder={t("select")}
                      classNamePrefix="react-select"
                      isDisabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  {!props.model.isActive ? (
                    <FormInputWrapper
                      label="is_active"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_isActive"
                    >
                      <CustomCheckbox
                        className="custom-control custom-checkbox z-index"
                        name="isActive"
                        id="isActive"
                        disabled={props.model.disabled}
                        value={props.model.isActive}
                      />
                    </FormInputWrapper>
                  ) : (
                    ""
                  )}
                </div>
              </AvForm>
            </TabPane>
            <TabPane tabId="peripheralsTab">
              <div className="form-height overflow-y">
                <PeripheralsTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="imagesTab">
              <div className="form-height overflow-y">
                <ImageTab {...props} />
              </div>
            </TabPane>
            <hr />
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_submit"
              >
                <Button
                  type="submit"
                  color="success"
                  form="machineConfigurationForm"
                  className="submit-button"
                  disabled={props.model.disabled}
                  onClick={() => addInvalidationClass(selectedMachineModel)}
                >
                  {props.model.id ? t("update") : t("submit")}
                </Button>
              </Protect>
            )}
          </TabContent>
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  machineModels: state.machineModels,
  machineConfigurationPeripherals:
    state.machineConfiguration.machineConfigurationPeripherals,
  machineConfigurationImages:
    state.machineConfiguration.machineConfigurationImages,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(machineConfigurationActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(machineConfigurationActions.updateItem(id, data, gridState)),
  getMachineConfigurationImages: (id) =>
    dispatch(machineConfigurationActions.getMachineConfigurationImages(id)),
  getMachineConfigurationPeripherals: (id) =>
    dispatch(
      machineConfigurationActions.getMachineConfigurationPeripherals(id)
    ),
  getMachineModelPeripheral: (id) =>
    dispatch(machineModelsActions.getAllPeripherals(id)),
  getMachineModelImages: (id) =>
    dispatch(machineModelsActions.getAllImages(id)),
  setMachineConfigurationImages: (data) =>
    dispatch(machineConfigurationActions.setMachineConfigurationImages(data)),
  setMachineConfigurationPeripherals: (data) =>
    dispatch(
      machineConfigurationActions.setMachineConfigurationPeripherals(data)
    ),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(MachineConfigurationForm);
