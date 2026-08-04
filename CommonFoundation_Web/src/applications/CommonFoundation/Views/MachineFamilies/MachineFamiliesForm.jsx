import React, { useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Row, Container, Col, Button } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { machineFamiliesActions } from "../../Redux/Actions";
import { machineFamiliesConstants } from "../../Constants";
import {
  allSharedComponents,
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";
import {
  GENERIC_CRUD,
  SCREEN_ELEMENT_TYPES,
} from "../../../../system/global-enums";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = machineFamiliesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const MachineFamiliesForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedVendor, setSelectedVendor] = useState(props.model.vendor);

  const handleSubmit = (event, values) => {
    let dataToSend;

    // check null case to submit form
    if (selectedVendor !== null) {
      dataToSend = {
        vendorId: selectedVendor.id,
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
              id="MachineFamiliesForm"
              onValidSubmit={handleSubmit}
            >
              <div className="row m-0">
                <FormInputWrapper
                  label="machine_families_name"
                  isRequired
                  itemName="field_name"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                >
                  <AvField
                    type="text"
                    name="name"
                    required
                    maxLength="50"
                    className="input-height"
                    value={props.model.name}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="machine_families_code"
                  isRequired
                  itemName="field_code"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                >
                  <AvField
                    type="text"
                    name="code"
                    required
                    maxLength="50"
                    className="input-height"
                    value={props.model.code}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>

                <FormInputWrapper
                  isRequired
                  label="vendors_manufactured_by"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_vendorId"
                >
                  <Select
                    required
                    name="vendorId"
                    options={props.allVendors}
                    value={selectedVendor}
                    onBlur={(e) => checkOnBlurValidation(e, selectedVendor, 0)}
                    onChange={(e) => {
                      setSelectedVendor(e);
                    }}
                    id="dropdownValidation"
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
                form="MachineFamiliesForm"
                className="submit-button"
                disabled={props.model.disabled}
                onClick={() => addInvalidationClass(selectedVendor)}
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
  allVendors: state.vendors.allVendors,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(machineFamiliesActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(machineFamiliesActions.updateItem(id, data, gridState)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(MachineFamiliesForm);
