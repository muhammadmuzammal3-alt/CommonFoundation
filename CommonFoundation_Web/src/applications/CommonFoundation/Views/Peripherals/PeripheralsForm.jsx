import React, { useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Row, Container, Col, Button } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { peripheralsActions } from "../../Redux/Actions";
import { peripheralsConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";
import {
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = peripheralsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const PeripheralsForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedPeripheralType, setSelectedPeripheralType] = useState(
    props.model.peripheralType
  );

  const handleSubmit = (event, values) => {
    let dataToSend;

    // check null case to submit form
    if (selectedPeripheralType !== null) {
      dataToSend = {
        peripheralTypeId: selectedPeripheralType.id,
        ...values,
      };
    } else {
      return;
    }

    // update case
    if (props.model.id) {
      props.updateItem(
        props.model.id,
        { ...props.model, ...dataToSend },
        props.gridState
      );
    } //add case
    else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="form-height-without-tabs scrollable">
            <AvForm
              className="form"
              id="PeripheralForm"
              onValidSubmit={handleSubmit}
            >
              <div className="row m-0">
                <FormInputWrapper
                  label="peripherals_name"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_name"
                >
                  <AvField
                    type="text"
                    name="name"
                    maxLength="50"
                    required
                    className="input-height"
                    value={props.model.name}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>

                <FormInputWrapper
                  isRequired
                  label="peripherals_types"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_peripheralTypeId"
                >
                  <Select
                    required
                    name="peripheralTypeId"
                    options={props.peripheralsTypes.allPeripheralsTypes}
                    value={selectedPeripheralType}
                    onBlur={(e) =>
                      checkOnBlurValidation(e, selectedPeripheralType, 0)
                    }
                    onChange={(e) => {
                      setSelectedPeripheralType(e);
                    }}
                    id="dropdownValidation"
                    maxMenuHeight={200}
                    getOptionLabel={(x) =>
                      x.codeAndName
                        .split(",")
                        .map((item) => t(item.trim()))
                        .join(", ")
                    }
                    getOptionValue={(x) => x.id}
                    className="react-select"
                    placeholder={t("select")}
                    classNamePrefix="react-select"
                    isDisabled={props.model.disabled}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="peripherals_code"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_code"
                >
                  <AvField
                    type="text"
                    name="code"
                    maxLength="50"
                    required
                    className="input-height"
                    value={props.model.code}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>
                {!props.model.isActive ? (
                  <FormInputWrapper
                    label="is_active"
                    itemName="field_isActive"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  >
                    <CustomCheckbox
                      id="isActive"
                      name="isActive"
                      value={props.model.isActive}
                      disabled={props.model.disabled}
                      className="custom-control custom-checkbox z-index"
                    />
                  </FormInputWrapper>
                ) : (
                  ""
                )}
              </div>
            </AvForm>
          </div>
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
                form="PeripheralForm"
                className="submit-button"
                disabled={props.model.disabled}
                onClick={() => {
                  addInvalidationClass(selectedPeripheralType);
                }}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            </Protect>
          )}
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  peripheralsTypes: state.peripheralsTypes,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(peripheralsActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(peripheralsActions.updateItem(id, data, gridState)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(PeripheralsForm);
