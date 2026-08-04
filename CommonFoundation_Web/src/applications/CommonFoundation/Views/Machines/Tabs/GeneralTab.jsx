import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import { Row, Col, Button, Container } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  SCREEN_ELEMENT_TYPES,
  GLOBAL_TABLE_ACTIONS,
} from "../../../../../system";
import {
  customToast,
  allSharedComponents,
  dateFormatToUTC,
  removeValidationProperty,
  addInvalidationProperty,
} from "../../../../../shared";
import {
  systemActions,
  machineActions,
  machineConfigurationActions,
} from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const {
  Protect,
  CustomCheckbox,
  FormInputWrapper,
  DatePickerWrapper,
  ReactTableWithoutPagination,
} = allSharedComponents;

let dummyId = 1;
const defaultForm = { serialNumber: "" };

const GeneralTab = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const TableConfiguration = {
    view: false,
    edit: false,
    delete: true,
    actionColumn: true,
    checkboxColumn: false,
  };

  const headers = [
    {
      id: "serialNumber",
      Header: t("machine_serial_number"),
      accessor: "serialNumber",
    },
  ];

  const [details, setDetails] = useState([]);
  const [machineForm, setMachineForm] = useState({ serialNumber: "" });
  const [selectedProductionDate, setSelectedProductionDate] = useState(null);
  const [selectedMachineConfiguration, setSelectedMachineConfiguration] =
    useState(null);

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      let newDetails = details.filter((x) => x.id !== data.id);
      setDetails(newDetails);
      setMachineForm(defaultForm);
    } else if (action === GLOBAL_TABLE_ACTIONS.EDIT) {
      setMachineForm(defaultForm);
      let object = { ...data };
      setMachineForm(object);
    }
  };

  const machineDetailSubmit = () => {
    var arr = [];
    if (machineForm.serialNumber === "") return;
    let object = {
      id: dummyId++,
      serialNumber: machineForm.serialNumber,
    };
    if (!details.find((x) => x.serialNumber === machineForm.serialNumber)) {
      arr.push(object);
    } else {
      customToast(t(t("duplicate_value_exist")), toast.TYPE.ERROR);
      return;
    }
    let newDetails = [...details, ...arr];
    setDetails(newDetails);
    setMachineForm(defaultForm);
  };

  const handleSubmit = (event, values) => {
    let serialNumberList = [];

    details.forEach(
      (x) => (serialNumberList = [...serialNumberList, x.serialNumber])
    );

    if (props.isBulkAdd && serialNumberList.length === 0) {
      customToast(t("machine_bulk_add"), toast.TYPE.ERROR);
      return;
    }

    if (props.machineConfigurationDetail.id === undefined) {
      customToast(t("please_select_machine_configuration"), toast.TYPE.ERROR);
      return;
    }

    let dataToSend = {
      ...values,
      productionDate:
        selectedProductionDate !== null
          ? dateFormatToUTC(selectedProductionDate)
          : null,
      config: selectedMachineConfiguration,
      imagePaths: props.machineImages,
      serialNumberList: serialNumberList,
    };
    props.setFormState({ ...props.formState, ...dataToSend });
    props.nextTab();
  };

  useEffect(() => {
    setSelectedMachineConfiguration(props.formState.config);
    setSelectedProductionDate(
      props.formState.productionDate
        ? new Date(props.formState.productionDate * 1000)
        : null
    );
  }, [props.model, props.formState]);

  useEffect(() => {
    if (selectedMachineConfiguration !== null) {
      props.enableMachineConfigurationDropdown(true);
      props.getMachineConfigurationDetail(selectedMachineConfiguration.id);
      props.getAllMachineConfigurationImages(selectedMachineConfiguration.id);
    }
    if (
      selectedMachineConfiguration !== null &&
      selectedMachineConfiguration !== props.model.config
    ) {
      props.setMachineImages([]);
    }
    //eslint-disable-next-line
  }, [selectedMachineConfiguration]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="machineForm"
            className="form"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              {props.isBulkAdd ? (
                ""
              ) : (
                <FormInputWrapper
                  isRequired
                  label="machine_serial_number"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_serialNumber"
                >
                  <AvField
                    required
                    type="text"
                    maxLength="50"
                    name="serialNumber"
                    className="input-height"
                    value={props.model.serialNumber}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>
              )}
              <FormInputWrapper
                label="machine_production_date"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_productionDate"
              >
                <div style={{ paddingTop: "4px" }}>
                  <DatePickerWrapper
                    selectedDate={selectedProductionDate}
                    setSelectedDate={setSelectedProductionDate}
                    disabled={props.model.disabled}
                  />
                </div>
              </FormInputWrapper>

              {props.isBulkAdd ? (
                ""
              ) : (
                <FormInputWrapper
                  isRequired
                  label="machine_configuration"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_configuration"
                >
                  <Select
                    styles={CustomStyle}
                    name="machineConfigurationId"
                    options={props.allMachineConfigurations}
                    value={selectedMachineConfiguration}
                    onChange={(e) => {
                      setSelectedMachineConfiguration(e);
                    }}
                    maxMenuHeight={200}
                    getOptionLabel={(x) => `${x.code} - ${x.name}`}
                    getOptionValue={(x) => x.id}
                    className=""
                    classNamePrefix=""
                    isDisabled={props.model.disabled}
                    isLoading={props.machineConfigurationDropdownFlag}
                    onBlur={() =>
                      addInvalidationProperty(
                        selectedMachineConfiguration
                          ? selectedMachineConfiguration
                          : [],
                        0
                      )
                    }
                    onMenuOpen={() =>
                      removeValidationProperty(
                        selectedMachineConfiguration
                          ? selectedMachineConfiguration
                          : [],
                        0
                      )
                    }
                  />
                </FormInputWrapper>
              )}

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
                    value={props.model.isActive}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>
              ) : (
                ""
              )}
              {props.isBulkAdd ? (
                <>
                  <FormInputWrapper
                    isRequired
                    label="machine_configuration"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_configuration"
                  >
                    <Select
                      styles={CustomStyle}
                      name="machineConfigurationId"
                      options={props.allMachineConfigurations}
                      value={selectedMachineConfiguration}
                      onChange={(e) => {
                        setSelectedMachineConfiguration(e);
                      }}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => x.name}
                      getOptionValue={(x) => x.id}
                      className=""
                      classNamePrefix=""
                      isDisabled={props.model.disabled}
                      isLoading={props.machineConfigurationDropdownFlag}
                      onBlur={() =>
                        addInvalidationProperty(
                          selectedMachineConfiguration
                            ? selectedMachineConfiguration
                            : [],
                          0
                        )
                      }
                      onMenuOpen={() =>
                        removeValidationProperty(
                          selectedMachineConfiguration
                            ? selectedMachineConfiguration
                            : [],
                          0
                        )
                      }
                    />
                  </FormInputWrapper>
                  <div className="col-12">
                    <hr />
                  </div>
                  <FormInputWrapper label="machine_serial_number">
                    <AvField
                      type="text"
                      maxLength="50"
                      name="serialNumber"
                      className="input-height"
                      onChange={(event) => {
                        setMachineForm({
                          ...machineForm,
                          serialNumber: event.target.value,
                        });
                      }}
                      value={machineForm.serialNumber}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label=""
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="machineDetail_add"
                  >
                    <Button
                      disabled={props.model.disabled}
                      type="button"
                      className="add-button-setting mb-0"
                      color="success"
                      size="sm"
                      onClick={machineDetailSubmit}
                    >
                      {t("insert")}
                    </Button>
                    <Button
                      disabled={props.model.disabled}
                      type="button"
                      className="add-button-setting mb-0"
                      color="success"
                      size="sm"
                      onClick={() => {
                        setMachineForm(defaultForm);
                      }}
                    >
                      {t("cancel")}
                    </Button>
                  </FormInputWrapper>
                  <Protect
                    itemType={SCREEN_ELEMENT_TYPES.TABLE}
                    itemName="grid_detail"
                  >
                    <div className="w-100 p-3">
                      <ReactTableWithoutPagination
                        disabled={props.model.disabled}
                        getData={getColumnData}
                        columns={headers}
                        data={details}
                        tableConfiguration={TableConfiguration}
                        itemName="machineDetail_delete"
                      />
                    </div>
                  </Protect>
                </>
              ) : (
                ""
              )}
            </div>
          </AvForm>
          <hr />
          <Button
            type="submit"
            color="success"
            form="machineForm"
            className={`icon icon--right btn btn-next btn-success btn-sm ${
              props.rtl === "rtl" ? "pull-left" : "pull-right"
            } `}
            disabled={props.model.disabled}
            onClick={() => addInvalidationProperty([], 0)}
          >
            <p>
              {t("next")} <ChevronRightIcon />
            </p>
          </Button>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  formState: state.machine.formState,
  machineImages: state.machine.machineImages,
  machineConfigurationDropdownFlag:
    state.system.machineConfigurationDropdownFlag,
  machineConfigurationDetail:
    state.machineConfiguration.machineConfigurationDetail,
  allMachineConfigurations: state.machineConfiguration.allMachineConfigurations,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(machineActions.setFormState(data)),
  getMachineConfigurationDetail: (id) =>
    dispatch(machineConfigurationActions.getMachineConfigurationDetail(id)),
  enableMachineConfigurationDropdown: (data) =>
    dispatch(systemActions.enableMachineConfigurationDropdown(data)),
  getAllMachineConfigurationImages: (id) =>
    dispatch(machineConfigurationActions.getAllMachineConfigurationImages(id)),
  setMachineImages: (data) => dispatch(machineActions.setMachineImages(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GeneralTab);
