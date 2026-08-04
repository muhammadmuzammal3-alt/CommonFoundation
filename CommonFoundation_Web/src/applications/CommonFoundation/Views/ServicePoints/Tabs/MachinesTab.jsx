import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Input, Button } from "reactstrap";
import { filterTypesConstant } from "../../../Constants";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { systemActions, machineActions } from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const {
  Protect,
  FormInputWrapper,
  DatePickerWrapper,
  ReactTableWithoutPagination,
} = allSharedComponents;

const MachineTab = (props) => {
  const { t } = useTranslation("common");

  const [selectedDate, setSelectedDate] = useState(null);
  const [selectedMachine, setSelectedMachine] = useState(null);

  const PeripheralsTable = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: false,
  };

  const PeripheralsHeaders = [
    {
      Header: t("peripherals_name"),
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: t("peripherals_code"),
      accessor: "code",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: "peripherals_types",
      accessor: "peripheralType.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
      Cell: ({ value }) => (value ? t(value) : ""),
    },
  ];

  const handleSubmit = () => {
    if (props.machineDetail.id === undefined) {
      addInvalidationProperty([], 4);
      return;
    }
    props.nextTab();
  };

  useEffect(() => {
    if (selectedMachine !== null) {
      props.enableMachineDropdown(true);
      props.getMachineDetail(selectedMachine.id);
    }
    //eslint-disable-next-line
  }, [selectedMachine]);

  useEffect(() => {
    if (props.machineDetail.productionDate) {
      setSelectedDate(new Date(props.machineDetail.productionDate * 1000));
    } else {
      setSelectedDate(null);
    }
  }, [props.machineDetail]);

  useEffect(() => {
    setSelectedMachine(props.formState.machine);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs_scrollable">
            <div>
              <div className="row m-0">
                <div className=" col-md-12 col-sm-12 col-12">
                  <div className="form__form-group">
                    <span className="form__form-group-label">
                      {t("machines")}
                    </span>
                    <span className="required-class"> *</span>
                    <div className="form__form-group-field">
                      <div className="form__form-group-input-wrap">
                        <Protect
                          itemType={SCREEN_ELEMENT_TYPES.FIELD}
                          itemName="field_machineId"
                        >
                          <Select
                            styles={CustomStyle}
                            name="machineId"
                            options={props.allMachines}
                            value={selectedMachine}
                            onChange={setSelectedMachine}
                            maxMenuHeight={200}
                            getOptionLabel={(x) => x.serialNumber}
                            getOptionValue={(x) => x.id}
                            className=""
                            classNamePrefix=""
                            isDisabled={
                              props.machineDropdownFlag || props.model.disabled
                            }
                            onBlur={() =>
                              addInvalidationProperty(
                                selectedMachine ? selectedMachine : [],
                                4
                              )
                            }
                            onMenuOpen={() =>
                              removeValidationProperty(
                                selectedMachine ? selectedMachine : [],
                                0
                              )
                            }
                          />
                        </Protect>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
              <div className="row m-0 form">
                <FormInputWrapper label="machine_serial_number">
                  <Input
                    type="text"
                    name="serialNumber"
                    className="form__form-group-field input-height"
                    value={
                      props.machineDetail.serialNumber !== undefined
                        ? props.machineDetail.serialNumber
                        : ""
                    }
                    disabled={true}
                  />
                </FormInputWrapper>
                <FormInputWrapper label="machine_production_date">
                  <DatePickerWrapper
                    selectedDate={selectedDate}
                    setSelectedDate={setSelectedDate}
                    disabled={true}
                  />
                </FormInputWrapper>
              </div>
            </div>
            <div className="m-0 wrapper-padding">
              <ReactTableWithoutPagination
                nestedModal={false}
                columns={[...PeripheralsHeaders]}
                data={
                  props.machineDetail.peripherals !== undefined
                    ? props.machineDetail.peripherals
                    : []
                }
                tableConfiguration={{ ...PeripheralsTable }}
              />
            </div>
            <div className="row pt-3 ml-2 mr-0 wrapper-padding">
              {props.machineDetail.images !== undefined
                ? props.machineDetail.images.map((img, index) => {
                    return (
                      <div
                        className="image-container img-border center-image"
                        key={index}
                      >
                        <img
                          id={index}
                          src={img.url}
                          alt=""
                          width="100%"
                          height="100%"
                          className="image-display"
                        />
                      </div>
                    );
                  })
                : ""}
            </div>
          </div>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            <Button
              type="button"
              color="success"
              className="icon icon--right btn btn-next btn-success btn-sm pull-right"
              onClick={handleSubmit}
              disabled={props.model.disabled}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  formState: state.servicePoints.formState,
  allMachines: state.machine.allMachines,
  machineDetail: state.machine.machineDetail,
  machineDropdownFlag: state.system.machineConfigurationDropdownFlag,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getMachineDetail: (id) => dispatch(machineActions.getMachineDetail(id)),
  enableMachineDropdown: (data) =>
    dispatch(systemActions.enableMachineConfigurationDropdown(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(MachineTab);
