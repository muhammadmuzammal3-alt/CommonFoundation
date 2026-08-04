import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { serviceGroupsActions } from "../../../Redux/Actions";
import { allSharedComponents } from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;

const GeneralTab = (props) => {
  const { t } = useTranslation("common");

  const handleSubmit = (event, values) => {
    props.setFormState({ ...props.formState, ...values });
    props.nextTab();
  };

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="serviceGroupForm"
            className="form"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              <FormInputWrapper
                isRequired
                label="service_point_groups_name"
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
                label="service_point_groups_code"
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
            </div>
          </AvForm>
          <hr />
          <Button
            type="submit"
            color="success"
            form="serviceGroupForm"
            className={`icon icon--right btn btn-next btn-success btn-sm ${
              props.rtl === "rtl" ? "pull-left" : "pull-right"
            } `}
            disabled={props.model.disabled}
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
  formState: state.serviceGroups.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(serviceGroupsActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GeneralTab);
