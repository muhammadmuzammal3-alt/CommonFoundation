import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Row, Container, Col, Button } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { peripheralsTypesActions } from "../../Redux/Actions";
import { peripheralsTypesConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = peripheralsTypesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const PeripheralsTypesForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const handleSubmit = (event, values) => {
    let dataToSend = {
      ...values,
    };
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
              id="PeripheralTypesForm"
              onValidSubmit={handleSubmit}
            >
              <div className="row m-0">
                <FormInputWrapper
                  label="peripheral_types_name"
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
                    value={t(props.model.name)}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="peripheral_types_code"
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
                form="PeripheralTypesForm"
                className="submit-button"
                disabled={props.model.disabled}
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
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(peripheralsTypesActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(peripheralsTypesActions.updateItem(id, data, gridState)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(PeripheralsTypesForm);
