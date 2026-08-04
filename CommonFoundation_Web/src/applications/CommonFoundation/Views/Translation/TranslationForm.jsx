import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Row, Container, Col, Button } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { translationActions } from "../../Redux/Actions";
import { translationConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = translationConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const TranslationForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  let supportedLanguages = window.config.supportedLanguages;

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const handleSubmit = (event, values) => {
    // update case
    if (props.model.id) {
      props.updateItem(
        props.model.id,
        {
          ...props.model,
          ...values,
          screenId:
            props.model.screen && props.model.screen.id !== 0
              ? props.model.screen.id
              : null,
        },
        props.gridState
      );
    }
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="form-height-without-tabs scrollable">
            <AvForm
              className="form"
              id="TranslationForm"
              onValidSubmit={handleSubmit}
            >
              <div className="row m-0">
                {props.model.screen ? (
                  <>
                    <FormInputWrapper
                      label="screenName"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_screenId"
                    >
                      <AvField
                        type="text"
                        name="screenId"
                        maxLength="50"
                        className="input-height"
                        value={t(props.model.screen.screenName)}
                        disabled={true}
                      />
                    </FormInputWrapper>

                    <div className="col-md-6 col-sm-6 col-12 d-flex align-items-center">
                      <div className="form__form-group">
                        <label
                          className="toggle-btn ml-0"
                          htmlFor="isConfigurationalData_toggle"
                        >
                          <input
                            className="toggle-btn__input"
                            type="checkbox"
                            name="isConfigurationalData_toggle"
                            id="isConfigurationalData_toggle"
                            checked={props.model.isConfigurationalData}
                            disabled={true}
                          />
                          <span className="toggle-btn__input-label switch__button" />
                          <span className="toggle__label ml-3 mr-3">
                            {t("isConfigurationalData")}
                          </span>
                        </label>
                      </div>
                    </div>
                  </>
                ) : (
                  ""
                )}

                {supportedLanguages.map((lng) =>
                  lng.id === 1 ? (
                    <FormInputWrapper
                      isRequired
                      label="english"
                      itemName="field_english"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    >
                      <AvField
                        type="text"
                        name="english"
                        maxLength="500"
                        className="input-height"
                        required
                        value={props.model.english}
                        disabled={
                          props.model.disabled ||
                          props.model.isConfigurationalData
                        }
                      />
                    </FormInputWrapper>
                  ) : lng.id === 2 ? (
                    <FormInputWrapper
                      label="translation_greek"
                      itemName="field_greek"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    >
                      <AvField
                        type="text"
                        name="greek"
                        maxLength="500"
                        className="input-height"
                        value={props.model.greek}
                        disabled={props.model.disabled}
                      />
                    </FormInputWrapper>
                  ) : lng.id === 3 ? (
                    <FormInputWrapper
                      label="translation_spanish"
                      itemName="field_spanish"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    >
                      <AvField
                        type="text"
                        name="spanish"
                        maxLength="500"
                        className="input-height"
                        value={props.model.spanish}
                        disabled={props.model.disabled}
                      />
                    </FormInputWrapper>
                  ) : (
                    ""
                  )
                )}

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
                form="TranslationForm"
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
  updateItem: (id, data, gridState) =>
    dispatch(translationActions.updateItem(id, data, gridState)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(TranslationForm);
